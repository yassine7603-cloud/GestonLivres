using GestonLivres;
using GestonLivres.GestionLivres;
using MySql.Data.MySqlClient;

string connectionString = "Server=localhost;Database=gestionlivres ;User ID=root; Password=root";



void AjouterLivre()
{
    Console.WriteLine("Ajout d'une nouvelle connexion !!!");
    Console.WriteLine("Titre : ");
    string titre = Console.ReadLine();
    Console.WriteLine("Auteur : ");
    string auteur = Console.ReadLine();
    Console.WriteLine("Annee de Publication : ");
    int anneepublication = int.Parse(Console.ReadLine());
    Console.WriteLine("Isbn : ");
   string isbn= Console.ReadLine();

    Livre livre = new Livre(titre, auteur, anneepublication, isbn);
    Console.WriteLine(livre);

    MySqlConnection connection = new MySqlConnection(connectionString);

    try
    {
        connection.Open();

        string query = "INSERT INTO Livre(Titre,Auteur,Anneepublication,Isbn) VALUES(@Titre,@Auteur,@Anneepublication,@Isbn)";

        MySqlCommand cmd = new MySqlCommand(query, connection);

        cmd.Parameters.AddWithValue("@Titre", livre.Titre);
        cmd.Parameters.AddWithValue("@Auteur", livre.Auteur);
        cmd.Parameters.AddWithValue("@Anneepublication", livre.AnneePublication);
        cmd.Parameters.AddWithValue("@Isbn", livre.Isbn);

        int rowAffected = cmd.ExecuteNonQuery();
        if (rowAffected > 0)
        {
            Console.WriteLine("Livre ajouté avec succés");
        }

    }
    catch (Exception e)
    { Console.WriteLine("Erreur : " + e.Message); }
    finally
    {
        connection.Close();
    }


}


void AfficherToutLesLivres()
{
    Console.WriteLine("------ Liste de livres -----------");

    string connectionString = "Server=localhost;Database=gestionlivres ;User ID=root; Password=root";



    MySqlConnection connection = new MySqlConnection(connectionString);

    try
    {
        connection.Open();
        string query = "SELECT * FROM livre";
        MySqlCommand cmd = new MySqlCommand(query, connection);
        
        MySqlDataReader reader = cmd.ExecuteReader();
        if(reader.HasRows)
        {
            while(reader.Read())
            {
                Livre l = new Livre(
                    reader.GetInt32("Id"),
                    reader.GetString("Titre"),
                    reader.GetString("Auteur"),
                    reader.GetInt32("Anneepublication"),
                    reader.GetString("Isbn")
                    );
                Console.WriteLine(l);
            }
            
        }
        else
        {
            Console.WriteLine("Aucun livre dans la base de donnée");
        }
        reader.Close();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Erreur : " + ex.Message);
    }
    finally
    {
        connection.Close();
    }
}

void RechercherParId()
{
    Console.WriteLine("-------  Recherche Par Id--------");
    Console.WriteLine("Id du livre cherché");
    int id = int.Parse(Console.ReadLine());

    string connectionString = "Server=localhost;Database=gestionlivres ;User ID=root; Password=root";

    MySqlConnection connection = new MySqlConnection(connectionString);

    try
    {

        connection.Open();
        string query = "SELECT * FROM Livre WHERE id = @id";
        MySqlCommand cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@id", id);

        MySqlDataReader reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            Livre l = new Livre(
                reader.GetInt32("id"),
                reader.GetString("Titre"),
                reader.GetString("Auteur"),
                reader.GetInt32("Anneepublication"),
                reader.GetString("Isbn")
                );
            Console.WriteLine("Livre trouvé ; " + l);
        }
        else
        {
            Console.WriteLine("Aucun livre trouvé avec cet id");
        }
        reader.Close();

    }
    catch(Exception ex)
    { Console.WriteLine("erreur : " + ex.Message); }
    finally
    {
        connection.Close();
    }
}

void UpdateLivre()
{
    Console.WriteLine("------- Modifier un Livre-------");
    Console.WriteLine(" Id du livre a modifier");
    var id = int.Parse(Console.ReadLine());

    MySqlConnection connection = new MySqlConnection(connectionString);

    try
    {
        connection.Open();

        string queryChek = "SELECT COUNT(*) FROM Livre WHERE id=@id";
        MySqlCommand cmdCheck = new MySqlCommand(queryChek, connection);
        cmdCheck.Parameters.AddWithValue("@id", id);
        int count = Convert.ToInt32(cmdCheck.ExecuteScalar());

        if(count==0)
        { Console.WriteLine("Aucun livre avec cet Id"); return; }


        Console.WriteLine("Nouveau Titre :");
        var titre = Console.ReadLine();
        Console.WriteLine("Nouvel Auteur :");
        var auteur = Console.ReadLine();
        Console.WriteLine("nouvel Anneeparution :");
        var anneepublication = int.Parse(Console.ReadLine());
        Console.WriteLine("Nouveau Isbn :");
        var isbn = Console.ReadLine();


        string query = "UPDATE Livre SET titre = @titre , auteur = @auteur , anneepublication = @anneepublication , isbn = @isbn WHERE id = @id";
        MySqlCommand cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@titre", titre);
        cmd.Parameters.AddWithValue("@auteur", auteur);
        cmd.Parameters.AddWithValue("@anneepublication", anneepublication);
        cmd.Parameters.AddWithValue("@isbn", isbn);

        int rowsAffected = cmd.ExecuteNonQuery();
        if (rowsAffected > 0)
        {
            Console.WriteLine("Livre modifié avec succès");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Erreur : " + ex.Message);
    }
    finally
    {
        connection.Close();
    }
}


void DeleteLivre()
{
    Console.WriteLine("--- Supprimer un livre ---");
    Console.WriteLine("Id de le Livre a supprimer :");
    int id = int.Parse(Console.ReadLine());

    MySqlConnection connection = new MySqlConnection(connectionString);
    try
    {
        connection.Open();

        string query = "DELETE FROM Livre WHERE id = @id";
        MySqlCommand cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@id", id);

        int rowsAffected = cmd.ExecuteNonQuery();

        if (rowsAffected > 0)
        {
            Console.WriteLine("Livre supprimé avec succès");
        }
        else
        {
            Console.WriteLine("Aucun Livre trouvée a cet ID");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Erreur :" + ex.Message);
    }
    finally
    {
        connection.Close();
    }
}

//AjouterLivre();
//AfficherToutLesLivres();
//RechercherParId();
//UpdateLivre();
DeleteLivre();