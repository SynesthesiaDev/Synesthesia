// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Immutable;
using Codon.Binary;
using DotNetty.Buffers;
using Synesthesia.Level.Registeries;
using Synesthesia.Utils.Extensions;

namespace Synesthesia.Level.Components;

public class EntityComponentPatch(Dictionary<string, EntityComponent> components)
{
    public EntityComponentPatch() : this([])
    {
    }

    public ImmutableDictionary<string, EntityComponent> Components => [.. components];

    public T Add<T>(T component) where T : EntityComponent
    {
        var id = EntityComponents.REGISTRY.GetByTypeOrThrow(typeof(T)).Id;
        return Add(id, component);
    }

    public T Add<T>(string id, T component) where T : EntityComponent
    {
        components[id] = component;
        return component;
    }

    public void Remove(string id) => components.Remove(id);

    public void Remove<T>() where T : EntityComponent
    {
        var id = EntityComponents.REGISTRY.GetByTypeOrThrow(typeof(T)).Id;
        Remove(id);
    }

    public T? GetOrNull<T>() where T : EntityComponent
    {
        var id = EntityComponents.REGISTRY.GetByTypeOrThrow(typeof(T)).Id;
        var item = components.GetOrNull(id);
        if (item == null) return null;
        return (T)item;
    }

    public T GetOrThrow<T>() where T : EntityComponent
    {
        var id = EntityComponents.REGISTRY.GetByTypeOrThrow(typeof(T)).Id;
        return (T)components.GetValueOrThrow(id);
    }

    internal class BinaryCodec : IBinaryCodec<EntityComponentPatch>
    {
        public void Write(IByteBuffer buffer, EntityComponentPatch value)
        {
            BinaryCodecs.VAR_INT.Write(buffer, value.Components.Count);
            foreach (var (id, component) in value.Components)
            {
                BinaryCodecs.STRING.Write(buffer, id);
                component.Encode(buffer);
            }
        }

        public EntityComponentPatch Read(IByteBuffer buffer)
        {
            var size = BinaryCodecs.VAR_INT.Read(buffer);
            var dict = new Dictionary<string, EntityComponent>();
            for (int i = 0; i < size; i++)
            {
                var id = BinaryCodecs.STRING.Read(buffer);
                var reference = EntityComponents.REGISTRY.GetByIdOrThrow(id);
                var component = (EntityComponent)reference.Codec.Read(buffer);
                dict[id] = component;
            }

            return new EntityComponentPatch(dict);
        }
    }
}
