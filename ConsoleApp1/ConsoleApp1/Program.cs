using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConsoleApp1
{

    public delegate void Validation();
    public abstract class Using
    {
        public Guid id { get; set; } = Guid.NewGuid();

        public string Username { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string? City { get; set; }
        public string? Phone { get; set; }

        public int Age { get; set; }
        public string Role { get; set; }

        public void UsernameTest()
        {
            if (string.IsNullOrWhiteSpace(Username))
                throw new Exception("Username boş ola bilməz.");

            if (Username.Length < 2)
                throw new Exception("Username minimum 2 simvol olmalıdır.");
        }

        public void PasswordTest()
        {
            if (string.IsNullOrWhiteSpace(Password))
                throw new Exception("Şifrə boş ola bilməz.");

            if (Password.Length < 8)
                throw new Exception("Şifrə minimum 8 simvol olmalıdır.");

            if (!Password.Any(char.IsUpper))
                throw new Exception("Şifrədə ən azı 1 böyük hərf olmalıdır.");

            if (!Password.Any(char.IsLower))
                throw new Exception("Şifrədə ən azı 1 kiçik hərf olmalıdır.");

            if (!Password.Any(char.IsDigit))
                throw new Exception("Şifrədə ən azı 1 rəqəm olmalıdır.");

        }

        public void NameTest()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new Exception("Ad boş ola bilməz.");

            if (!Name.All(char.IsLetter))
                throw new Exception("Ad yalnız hərflərdən ibarət olmalıdır.");
        }

        public void SurnameTest()
        {
            if (string.IsNullOrWhiteSpace(Surname))
                throw new Exception("Soyad boş ola bilməz.");

            if (!Surname.All(char.IsLetter))
                throw new Exception("Soyad yalnız hərflərdən ibarət olmalıdır.");
        }

        public void CityTest()
        {
            if (!string.IsNullOrWhiteSpace(City) && !City.All(char.IsLetter))
                throw new Exception("Şəhər adı yalnız hərflərdən ibarət olmalıdır.");
        }

        public void PhoneTest()
        {
            if (string.IsNullOrWhiteSpace(Phone))
                throw new Exception("Telefon boş ola bilməz.");

            if (Phone.Length != 10)
                throw new Exception("Telefon 10 rəqəmdən ibarət olmalıdır.");

            if (!Phone.All(char.IsDigit))
                throw new Exception("Telefon yalnız rəqəmlərdən ibarət olmalıdır.");
        }

        public void RoleTest()
        {
            if (string.IsNullOrWhiteSpace(Role))
                throw new Exception("Rol boş ola bilməz.");
        }

        public void Validate()
        {
            Validation validation = UsernameTest;
            validation += PasswordTest;
            validation += NameTest;
            validation += SurnameTest;
            validation += CityTest;
            validation += PhoneTest;
            validation += RoleTest;
            validation?.Invoke();
        }


        public Using(string username, string password, string name, string surname, string city, string phone, int age, string role)
        {
            Username = username;
            Password = password;
            Name = name;
            Surname = surname;
            City = city;
            Phone = phone;
            Age = age;
            Role = role;
        }

        public override string ToString()
        {
            return $"Id {id}, Username: {Username}, Password: {Password}, Name: {Name}, Surname{Surname}, City: {City}, Phone{Phone}, Age{Age}, Role{Role} ";
        }
    }



    class Worker : Using
    {
        public List<cv> cvs { get; set; } = new List<cv>();
        public List<string> Notifications { get; set; } = new List<string>();
        public Worker(string username, string password, string name, string surname, string city, string phone, int age, string role)
            : base(username, password, name, surname, city, phone, age, role) { }

    }
    class Employer : Using
    {

        public List<Vacancy> Vacancies { get; set; } = new List<Vacancy>();
        public List<string> Notifications { get; set; } = new List<string>();
        public Employer(string username, string password, string name, string surname, string city, string phone, int age, string role)
            : base(username, password, name, surname, city, phone, age, role) { }

    }

    class Vacancy
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Description { get; set; }
        public List<string> RequiredSkills { get; set; } = new List<string>();

    }

    class cv
    {

        public string Specialty { get; set; }
        public string School { get; set; }
        public int UniversityScore { get; set; }
        public List<string> Skills { get; set; } = new List<string>();
        public List<string> Companies { get; set; } = new List<string>();
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Dictionary<string, string> Languages { get; set; } = new Dictionary<string, string>();
        public bool HasHonorsDiploma { get; set; }
        public string GitLink { get; set; }
        public string LinkedinLink { get; set; }

    }


    class Program
    {
        static List<Worker> workers = new List<Worker>();
        static List<Employer> employers = new List<Employer>();

        const string WorkersFile = "workers.json";
        const string EmployersFile = "employers.json";

        static Using? currentUser = null;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            LoadData();

            bool running = true;
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("===== ƏSAS MENYU =====");
                Console.WriteLine("1. Qeydiyyatdan keç");
                Console.WriteLine("2. Daxil ol");
                Console.WriteLine("0. Çıxış");
                Console.Write("Seçim: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        RegisterUser();
                        break;
                    case "2":
                        LoginUser();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Yanlış seçim.");
                        break;
                }
            }

            SaveData();
        }


        static List<string> SplitToList(string input)
        {
            List<string> result = new List<string>();
            string[] parts = input.Split(',');

            foreach (string part in parts)
            {
                string trimmed = part.Trim();
                if (trimmed.Length > 0)
                    result.Add(trimmed);
            }

            return result;
        }

        static bool UsernameExists(string username)
        {
            foreach (var w in workers)
            {
                if (w.Username == username)
                    return true;
            }

            foreach (var e in employers)
            {
                if (e.Username == username)
                    return true;
            }

            return false;
        }

        static Worker? FindWorker(string username, string password)
        {
            foreach (var w in workers)
            {
                if (w.Username == username && w.Password == password)
                    return w;
            }

            return null;
        }

        static Employer? FindEmployer(string username, string password)
        {
            foreach (var e in employers)
            {
                if (e.Username == username && e.Password == password)
                    return e;
            }

            return null;
        }
        static List<Vacancy> GetAllVacancies()
        {
            List<Vacancy> result = new List<Vacancy>();

            foreach (var e in employers)
            {
                foreach (var v in e.Vacancies)
                {
                    result.Add(v);
                }
            }

            return result;
        }


        static Employer? FindEmployerByVacancyTitle(string title, out Vacancy? foundVacancy)
        {
            foreach (var e in employers)
            {
                foreach (var v in e.Vacancies)
                {
                    if (string.Equals(v.Title, title, StringComparison.OrdinalIgnoreCase))
                    {
                        foundVacancy = v;
                        return e;
                    }
                }
            }

            foundVacancy = null;
            return null;
        }

 
        static List<string> GetRequiredSkillsLower(Employer employer)
        {
            List<string> result = new List<string>();

            foreach (var v in employer.Vacancies)
            {
                foreach (var skill in v.RequiredSkills)
                {
                    string lower = skill.ToLower();
                    if (!result.Contains(lower))
                        result.Add(lower);
                }
            }

            return result;
        }

  
        static bool WorkerHasAnySkill(Worker worker, List<string> skillsLower)
        {
            foreach (var c in worker.cvs)
            {
                foreach (var skill in c.Skills)
                {
                    if (skillsLower.Contains(skill.ToLower()))
                        return true;
                }
            }

            return false;
        }

        static void RegisterUser()
        {
            Console.WriteLine();
            Console.WriteLine("1. İşçi (Worker) kimi qeydiyyat");
            Console.WriteLine("2. İşəgötürən (Employer) kimi qeydiyyat");
            Console.Write("Seçim: ");
            string? choice = Console.ReadLine();

            if (choice != "1" && choice != "2")
            {
                Console.WriteLine("Yanlış seçim.");
                return;
            }

            try
            {
                Console.Write("Username: ");
                string username = Console.ReadLine() ?? "";

                if (UsernameExists(username))
                    throw new Exception("Bu istifadəçi adı artıq mövcuddur.");

                Console.Write("Password: ");
                string password = Console.ReadLine() ?? "";

                Console.Write("Ad: ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Soyad: ");
                string surname = Console.ReadLine() ?? "";

                Console.Write("Şəhər: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Telefon (10 rəqəm): ");
                string phone = Console.ReadLine() ?? "";

                Console.Write("Yaş: ");
                int age = int.TryParse(Console.ReadLine(), out int parsedAge) ? parsedAge : 0;

                string role = choice == "1" ? "Worker" : "Employer";

                if (choice == "1")
                {
                    Worker worker = new Worker(username, password, name, surname, city, phone, age, role);
                    worker.Validate();
                    workers.Add(worker);
                    Console.WriteLine("İşçi qeydiyyatı uğurla tamamlandı.");
                }
                else
                {
                    Employer employer = new Employer(username, password, name, surname, city, phone, age, role);
                    employer.Validate();
                    employers.Add(employer);
                    Console.WriteLine("İşəgötürən qeydiyyatı uğurla tamamlandı.");
                }

                SaveData();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
            }
        }

        static void LoginUser()
        {
            Console.Write("Username: ");
            string username = Console.ReadLine() ?? "";
            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            Worker? worker = FindWorker(username, password);
            if (worker != null)
            {
                currentUser = worker;
                Console.WriteLine($"Xoş gəldiniz, {worker.Name}!");
                WorkerMenu(worker);
                return;
            }

            Employer? employer = FindEmployer(username, password);
            if (employer != null)
            {
                currentUser = employer;
                Console.WriteLine($"Xoş gəldiniz, {employer.Name}!");
                EmployerMenu(employer);
                return;
            }

            Console.WriteLine("İstifadəçi adı və ya şifrə yanlışdır.");
        }
        

        static void WorkerMenu(Worker worker)
        {
            bool inMenu = true;
            while (inMenu)
            {
                Console.WriteLine();
                Console.WriteLine($" İŞÇİ MENYUSU ({worker.Username}) ");
                Console.WriteLine("1. CV əlavə et");
                Console.WriteLine("2. CV-lərimi göstər");
                Console.WriteLine("3. Bütün vakansiyalara bax");
                Console.WriteLine("4. Vakansiyaya müraciət et");
                Console.WriteLine("5. Bildirişlərimə bax");
                Console.WriteLine("0. Çıxış (logout)");
                Console.Write("Seçim: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        AddCv(worker);
                        break;
                    case "2":
                        ShowCvs(worker);
                        break;
                    case "3":
                        ShowAllVacancies();
                        break;
                    case "4":
                        ApplyToVacancy(worker);
                        break;
                    case "5":
                        ShowNotifications(worker.Notifications);
                        break;
                    case "0":
                        currentUser = null;
                        inMenu = false;
                        break;
                    default:
                        Console.WriteLine("Yanlış seçim.");
                        break;
                }
            }
        }

        static void AddCv(Worker worker)
        {
            try
            {
                cv newCv = new cv();

                Console.Write("İxtisas: ");
                newCv.Specialty = Console.ReadLine() ?? "";

                Console.Write("Universitet: ");
                newCv.School = Console.ReadLine() ?? "";

                Console.Write("Universitet balı: ");
                newCv.UniversityScore = int.TryParse(Console.ReadLine(), out int score) ? score : 0;

                Console.Write("Bacarıqlar (vergüllə ayırın): ");
                newCv.Skills = SplitToList(Console.ReadLine() ?? "");

                Console.Write("İş təcrübəsi olan şirkətlər (vergüllə ayırın): ");
                newCv.Companies = SplitToList(Console.ReadLine() ?? "");

                Console.Write("İş başlama tarixi (yyyy-MM-dd): ");
                DateTime.TryParse(Console.ReadLine(), out DateTime start);
                newCv.StartDate = start;

                Console.Write("İş bitmə tarixi (yyyy-MM-dd): ");
                DateTime.TryParse(Console.ReadLine(), out DateTime end);
                newCv.EndDate = end;

                Console.Write("Fərqlənmə diplomu varmı? (b/x): ");
                newCv.HasHonorsDiploma = (Console.ReadLine() ?? "").Trim().ToLower() == "b";

                Console.Write("GitHub/GitLab linki: ");
                newCv.GitLink = Console.ReadLine() ?? "";

                Console.Write("LinkedIn linki: ");
                newCv.LinkedinLink = Console.ReadLine() ?? "";

                worker.cvs.Add(newCv);
                SaveData();
                Console.WriteLine("CV uğurla əlavə olundu.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Xəta: {ex.Message}");
            }
        }

        static void ShowCvs(Worker worker)
        {
            if (worker.cvs.Count == 0)
            {
                Console.WriteLine("Hələ heç bir CV əlavə etməmisiniz.");
                return;
            }

            foreach (var c in worker.cvs)
            {
                string skills = string.Join(", ", c.Skills);
                string diploma = c.HasHonorsDiploma ? "Bəli" : "Xeyr";
                Console.WriteLine($"- İxtisas: {c.Specialty}, Universitet: {c.School}, Bal: {c.UniversityScore}, " + $"Bacarıqlar: {skills}, Fərqlənmə diplomu: {diploma}");
            }
        }

        static void ApplyToVacancy(Worker worker)
        {
            List<Vacancy> allVacancies = GetAllVacancies();

            if (allVacancies.Count == 0)
            {
                Console.WriteLine("Hazırda heç bir vakansiya yoxdur.");
                return;
            }

            ShowAllVacancies();
            Console.Write("Müraciət etmək istədiyiniz vakansiyanın adını daxil edin: ");
            string title = Console.ReadLine() ?? "";

            Employer? owner = FindEmployerByVacancyTitle(title, out Vacancy? foundVacancy);

            if (owner == null || foundVacancy == null)
            {
                Console.WriteLine("Bu adda vakansiya tapılmadı.");
                return;
            }

            owner.Notifications.Add($"{worker.Name} {worker.Surname} ({worker.Username}) \"{foundVacancy.Title}\" vakansiyasına müraciət etdi.");
            worker.Notifications.Add($"\"{foundVacancy.Title}\" vakansiyasına müraciətiniz göndərildi.");
            SaveData();
            Console.WriteLine("Müraciətiniz uğurla göndərildi.");
        }

       

        static void EmployerMenu(Employer employer)
        {
            bool inMenu = true;
            while (inMenu)
            {
                Console.WriteLine();
                Console.WriteLine($"    İŞƏGÖTÜRƏN MENYUSU ({employer.Username}) ");
                Console.WriteLine("1. Vakansiya əlavə et");
                Console.WriteLine("2. Vakansiyalarımı göstər");
                Console.WriteLine("3. Uyğun namizədlərin CV-lərinə bax");
                Console.WriteLine("4. Bildirişlərimə bax");
                Console.WriteLine("0. Çıxış (logout)");
                Console.Write("Seçim: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        AddVacancy(employer);
                        break;
                    case "2":
                        ShowVacancies(employer);
                        break;
                    case "3":
                        ShowMatchingCvs(employer);
                        break;
                    case "4":
                        ShowNotifications(employer.Notifications);
                        break;
                    case "0":
                        currentUser = null;
                        inMenu = false;
                        break;
                    default:
                        Console.WriteLine("Yanlış seçim.");
                        break;
                }
            }
        }

        static void AddVacancy(Employer employer)
        {
            Vacancy vacancy = new Vacancy();

            Console.Write("Vakansiya adı: ");
            vacancy.Title = Console.ReadLine() ?? "";

            Console.Write("Təsvir: ");
            vacancy.Description = Console.ReadLine() ?? "";

            Console.Write("Tələb olunan bacarıqlar (vergüllə ayırın): ");
            vacancy.RequiredSkills = SplitToList(Console.ReadLine() ?? "");

            employer.Vacancies.Add(vacancy);
            SaveData();
            Console.WriteLine("Vakansiya uğurla əlavə olundu.");
        }

        static void ShowVacancies(Employer employer)
        {
            if (employer.Vacancies.Count == 0)
            {
                Console.WriteLine("Hələ heç bir vakansiya əlavə etməmisiniz.");
                return;
            }

            foreach (var v in employer.Vacancies)
            {
                string skills = string.Join(", ", v.RequiredSkills);
                Console.WriteLine($"- {v.Title}: {v.Description} | Bacarıqlar: {skills}");
            }
        }

        static void ShowMatchingCvs(Employer employer)
        {
            if (employer.Vacancies.Count == 0)
            {
                Console.WriteLine("Uyğunlaşdırma üçün əvvəlcə vakansiya əlavə edin.");
                return;
            }

            List<string> requiredSkills = GetRequiredSkillsLower(employer);
            List<Worker> matches = new List<Worker>();

            foreach (var w in workers)
            {
                if (WorkerHasAnySkill(w, requiredSkills))
                    matches.Add(w);
            }

            if (matches.Count == 0)
            {
                Console.WriteLine("Uyğun namizəd tapılmadı.");
                return;
            }

            foreach (var w in matches)
            {
                Console.WriteLine($"- {w.Name} {w.Surname} ({w.Username}), Tel: {w.Phone}");
                foreach (var c in w.cvs)
                {
                    string skills = string.Join(", ", c.Skills);
                    Console.WriteLine($"    İxtisas: {c.Specialty}, Bacarıqlar: {skills}");
                }
            }
        }


        static void ShowAllVacancies()
        {
            List<Vacancy> allVacancies = GetAllVacancies();

            if (allVacancies.Count == 0)
            {
                Console.WriteLine("Hazırda heç bir vakansiya yoxdur.");
                return;
            }

            foreach (var v in allVacancies)
            {
                string skills = string.Join(", ", v.RequiredSkills);
                Console.WriteLine($"- {v.Title}: {v.Description} | Bacarıqlar: {skills}");
            }
        }

        static void ShowNotifications(List<string> notifications)
        {
            if (notifications.Count == 0)
            {
                Console.WriteLine("Bildiriş yoxdur.");
                return;
            }

            foreach (var n in notifications)
                Console.WriteLine($"- {n}");
        }



        static void SaveData()
        {
            FileStorage.SaveList(WorkersFile, workers);
            FileStorage.SaveList(EmployersFile, employers);
        }

     

        static void LoadData()
        {
            try
            {
                workers = FileStorage.LoadList<Worker>(WorkersFile);
                employers = FileStorage.LoadList<Employer>(EmployersFile);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Məlumatları yükləyərkən xəta baş verdi: {ex.Message}");
            }
        }
    }
}
