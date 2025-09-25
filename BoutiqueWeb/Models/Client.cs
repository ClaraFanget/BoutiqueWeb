using System.Text.RegularExpressions;

public class Client
{
    public int Id { get; set; }
    public string Nom { get; set; } = null!;
    public string Prenom { get; set; } = null!;
    public string Adresse { get; set; } = null!;

    public Client() { }

    public Client(ClientDTO clientDTO)
    {
        if (!IsNameValid(clientDTO.Nom))
        {
            throw new ArgumentException("Le nom ne peut contenir que des lettres !");
        }
        Nom = clientDTO.Nom;

        // Vérification que le prénom ne contient que des lettres
        if (!IsNameValid(clientDTO.Prenom))
        {
            throw new ArgumentException("Le prénom ne peut contenir que des lettres !");
        }

        if (clientDTO.Id < 0)
        {
            throw new ArgumentException("L'ID doit être supérieur à 0 !");
        }

        Id = clientDTO.Id;
        Nom = clientDTO.Nom;
        Prenom = clientDTO.Prenom;
        Adresse = clientDTO.Adresse;
    }

    public bool IsNameValid(string value)
    {
        return Regex.IsMatch(value, @"^[a-zA-Z]+$");
    }
}
