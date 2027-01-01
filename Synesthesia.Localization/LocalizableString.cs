using Synesthesia.Utils.Types;

namespace Synesthesia.Localization;

public record LocalizableString(string? Id, IEither<string, PluralString> Form, long? Count)
{
    public override string ToString()
    {
        return $"LocalizableString(Id={Id}, Form=, Count={Count}";
    }

    public void AssertId()
    {
        if (Id == null) throw new InvalidOperationException("Id is not set");
    }

    public bool IsPlural => Form is Right<string, PluralString>;

    public PluralString FormAsPlural()
    {
        return !IsPlural ? throw new InvalidOperationException($"LocalizableString `{Id}` is not plural") : ((Right<string, PluralString>)Form).Value;
    }

    public string FormAsBasic()
    {
        return IsPlural ? throw new InvalidOperationException($"LocalizableString `{Id}` is plural") : ((Left<string, PluralString>)Form).Value;
    }

    public static implicit operator LocalizableString(string text) => new LocalizableString(null, new Left<string, PluralString>(text), null);
}
