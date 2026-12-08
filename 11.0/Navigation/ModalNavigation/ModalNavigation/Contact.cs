namespace ModalNavigation;

public class Contact
{
	public string Name { get; set; } = string.Empty;

	public int Age { get; set; }

	public string Occupation { get; set; } = string.Empty;

	public string Country { get; set; } = string.Empty;

	// "Jane Doe" -> "JD", shown in the avatar.
	public string Initials => string.Concat(Name
		.Split(' ', StringSplitOptions.RemoveEmptyEntries)
		.Select(part => part[0]));

	public override string ToString()
	{
		return Name;
	}

}