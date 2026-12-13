// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using Codon.Binary;
using Synesthesia.Level.Registeries;
using Synesthesia.Utils.Extensions;

namespace Synesthesia.Level;

public abstract class Registry<T> where T : IRegistryItem
{

    private readonly Dictionary<string, RegistryReference> idToReferenceMap = [];
    private readonly Dictionary<Type, RegistryReference> idToTypeMap = [];

    public RegistryReference Add<TD>(string id, IBinaryCodec<TD> codec) where TD : T
    {
        var reference = new RegistryReference(id, typeof(TD), (IBinaryCodec<IRegistryItem>)codec);
        idToReferenceMap[id] = reference;
        return reference;
    }

    public RegistryReference? GetByIdOrNull(string id) => idToReferenceMap.GetOrNull(id);
    public RegistryReference GetByIdOrThrow(string id) => idToReferenceMap.GetValueOrThrow(id);

    public RegistryReference? GetByTypeOrNull(Type type) => idToTypeMap.GetOrNull(type);
    public RegistryReference GetByTypeOrThrow(Type type) => idToTypeMap.GetValueOrThrow(type);


}
