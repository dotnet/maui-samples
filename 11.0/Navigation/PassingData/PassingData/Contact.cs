namespace PassingData;

public class Contact
{
    public string? Name { get; set; }
    public int Age { get; set; }
    public string? Occupation { get; set; }
    public string? Country { get; set; }

    // "Jane Doe" -> "JD", shown in the avatar.
    public string Initials => string.Concat((Name ?? string.Empty)
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Select(part => part[0]));

    public override string ToString()
    {
        return Name ?? "";
    }
}
