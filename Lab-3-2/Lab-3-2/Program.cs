using System.ComponentModel.DataAnnotations;

namespace Lab_3_2
{
    internal class Program
    {
        class Account
        {
            string email;
            string name;
            string surname;
            string firstname;
            int age;
            public string Email
            {
                get 
                { 
                    return email;
                }
                set 
                { 
                    email = value;
                }
            }
            public string Name
            {
                get 
                { 
                    return name;
                }
                set 
                { 
                    name = value;
                }
            }
            public string Surname
            {
                get 
                { 
                    return surname;
                }
                set
                { 
                    surname = value;
                }
            }
            public string Firstname
            {
                get 
                { 
                    return firstname; 
                }
                set 
                { 
                    firstname = value; 
                }
            }
            public int Age
            {
                get
                {
                    return age;
                }
                set 
                { 
                    age = value; 
                }
            }

            public Account(string email, string name, string surname, string firstname, int age)
            {
                Email = email;
                Name = name;
                Surname = surname;
                Firstname = firstname;
                Age = age;
            }
        }
        interface IProfilePhoto
        {
            void AddPhoto(string photoname);
            void CreateAlbum(string[] albumname);
        }

        class PhotoFunctionPost : IProfilePhoto
        {
            Account account;

            public PhotoFunctionPost(Account account)
            {
                this.account = account;
            }
            public void AddPhoto(string photoname)
            {
                Console.WriteLine($"Photo {photoname} posted by {account.Name} {account.Surname}");
            }
            public void CreateAlbum(string[] albumname)
            {
                Console.WriteLine($"Albumname was created by {account.Name} {account.Surname}. That includes:");
                foreach (var album in albumname)
                {
                    Console.WriteLine($"\t {album}");
                }
            }
        }

        class ProxyProfile: IProfilePhoto
        {
            Account account;
            PhotoFunctionPost profile;

            public ProxyProfile(Account account)
            {
                this.account = account;
            }

            bool CheckStatus()
            {
                if(account.Name != null && account.Surname != null && account.Age > 0 && account.Firstname != null && account.Email != null)
                {
                    return true;
                }
                return false;
            }

            public void AddPhoto(string photoname)
            {
                if(CheckStatus())
                {
                    if(profile == null)
                    {
                        profile = new PhotoFunctionPost(account);
                    }
                    profile.AddPhoto(photoname);
                }
            }
            public void CreateAlbum(string[] albumname)
            {
                if (CheckStatus())
                {
                    if (profile == null)
                    {
                        profile = new PhotoFunctionPost(account);
                    }
                    profile.CreateAlbum(albumname);
                }
            }
        }
        static void Main(string[] args)
        {
            Account ac1 = new Account("den@gm.com", "Dima", "Denus", "Ruslanov", 19);
            Account ac2 = new Account(null, "Dima", "Denus", "Ruslanov", 0);
            ProxyProfile profile1 = new ProxyProfile(ac1);
            ProxyProfile profile2 = new ProxyProfile(ac2);
            string[] album = {"FIELD", "LAKE","RIVER"};
            string[] album2 = { "UGLY HOLE", "UGLY MINE", "RIVER" };
            profile2.AddPhoto("BEATIFUL PHOTO");
            profile2.CreateAlbum(album); 
            profile1.AddPhoto("UGLY PHOTO");
            profile1.CreateAlbum(album2);
        }
    }
}
