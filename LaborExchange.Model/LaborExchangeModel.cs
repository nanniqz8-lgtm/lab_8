using System;
using System.Collections.Generic;
using System.Linq;

namespace LaborExchange.Model
{
    /// <summary>
    /// кастомний клас виключення для обробки помилок предметної галузі
    /// </summary>
    public class LaborExchangeException : Exception
    {
        public LaborExchangeException(string message) : base(message) { }
    }

    /// <summary>
    /// інтерфейс для об'єктів, серед яких можна здійснювати пошук
    /// </summary>
    public interface ISearchable
    {
        bool Matches(string keyword);
    }

    /// <summary>
    /// абстрактний базовий клас для людини
    /// </summary>
    public abstract class Person
    {
        public Guid Id { get; protected set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        protected Person(string firstName, string lastName)
        {
            Id = Guid.NewGuid();
            FirstName = firstName;
            LastName = lastName;
        }

        public virtual string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }
    }

    /// <summary>
    /// клас резюме
    /// </summary>
    public class Resume
    {
        public string Skills { get; set; }
        
        public string DesiredPosition { get; set; }

        public Resume(string desiredPosition, string skills)
        {
            DesiredPosition = desiredPosition;
            Skills = skills;
        }

        public override string ToString()
        {
            return $"Посада: {DesiredPosition}, Навички: {Skills}";
        }
    }

    /// <summary>
    /// клас безробітного, успадковується від Person
    /// </summary>
    public class Unemployed : Person, ISearchable
    {
        public Resume PersonalResume { get; private set; }

        public Unemployed(string firstName, string lastName, string desiredPosition, string skills) 
            : base(firstName, lastName)
        {
            PersonalResume = new Resume(desiredPosition, skills);
        }

        public bool Matches(string keyword)
        {
            if (string.IsNullOrEmpty(keyword)) return false;
            var lowerKeyword = keyword.ToLower();
            return FirstName.ToLower().Contains(lowerKeyword) || 
                   LastName.ToLower().Contains(lowerKeyword) ||
                   PersonalResume.Skills.ToLower().Contains(lowerKeyword) ||
                   PersonalResume.DesiredPosition.ToLower().Contains(lowerKeyword);
        }

        public override string ToString()
        {
            return $"Безробітний: {GetFullName()} | {PersonalResume.DesiredPosition}";
        }
    }

    /// <summary>
    /// клас фірми-замовника.
    /// Успадковується від Person, оскільки замовником може бути фізична особа-підприємець (ФОП) 
    /// або в системі фіксується конкретна контактна особа, яка представляє компанію.
    /// </summary>
    public class Employer : Person
    {

        public string CompanyName { get; set; }

        public Employer(string firstName, string lastName, string companyName) 
            : base(firstName, lastName)
        {
            CompanyName = companyName;
        }


        public override string ToString()
        {
            return $"Замовник: {CompanyName} (Контактна особа: {GetFullName()})";
        }
    }

    /// <summary>
    /// клас вакансії
    /// </summary>
    public class Vacancy : ISearchable
    {
        public Guid Id { get; private set; }
        public string Title { get; set; }
        
        public string Description { get; set; }
        public Employer Provider { get; set; }


        public Vacancy(string title, string description, Employer provider)
        {
            if (provider == null) throw new LaborExchangeException("Вакансія повинна мати замовника.");
            
            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            Provider = provider;
        }

        public bool Matches(string keyword)
        {
            if (string.IsNullOrEmpty(keyword)) return false;
            var lowerKeyword = keyword.ToLower();
            return Title.ToLower().Contains(lowerKeyword) || 
                   Description.ToLower().Contains(lowerKeyword) ||
                   Provider.CompanyName.ToLower().Contains(lowerKeyword);
        }

        public override string ToString()
        {
            return $"Вакансія: '{Title}' від {Provider.CompanyName} - {Description}";
        }
    }

    /// <summary>
    /// клас категорії
    /// </summary>
    public class Category
    {

        public string Name { get; set; }
        public List<Vacancy> Vacancies { get; private set; }

        public List<Resume> Resumes { get; private set; }

        public Category(string name)
        {
            Name = name;
            Vacancies = new List<Vacancy>();
            Resumes = new List<Resume>();
        }

        public void AddVacancy(Vacancy vacancy)
        {
            if (vacancy == null) throw new LaborExchangeException("Вакансія не може бути порожньою.");
            Vacancies.Add(vacancy);
        }

        public void RemoveVacancy(Vacancy vacancy) => Vacancies.Remove(vacancy);

        public void AddResume(Resume resume)
        {
            if (resume == null) throw new LaborExchangeException("Резюме не може бути порожнім.");
            Resumes.Add(resume);
        }

        public void RemoveResume(Resume resume) => Resumes.Remove(resume);

        public override string ToString() => $"Категорія: {Name} (Вакансій: {Vacancies.Count}, Резюме: {Resumes.Count})";
    }

    /// <summary>
    /// головний клас системи
    /// </summary>
    public class EmploymentCenter
    {
        private List<Unemployed> _unemployedList;
        private List<Employer> _employersList;
        private List<Category> _categories;

        public EmploymentCenter()
        {
            _unemployedList = new List<Unemployed>();
            _employersList = new List<Employer>();
            _categories = new List<Category>();
        }

        public void AddCategory(Category category) => _categories.Add(category);
        
        public void RemoveCategory(Category category) => _categories.Remove(category);
        
        public IEnumerable<Category> GetCategories() => _categories;


        public void RegisterUnemployed(Unemployed person) => _unemployedList.Add(person);
        
        public void RemoveUnemployed(Unemployed person) => _unemployedList.Remove(person);
        
        public IEnumerable<Unemployed> GetUnemployedSortedByName() => _unemployedList.OrderBy(u => u.FirstName);
        
        public IEnumerable<Unemployed> GetUnemployedSortedByLastName() => _unemployedList.OrderBy(u => u.LastName);

        public void RegisterEmployer(Employer employer) => _employersList.Add(employer);
        
        public void RemoveEmployer(Employer employer) => _employersList.Remove(employer);
        
        public IEnumerable<Employer> GetEmployersSortedByCompanyName() => _employersList.OrderBy(e => e.CompanyName);
        
        public IEnumerable<Employer> GetEmployersSortedByLastName() => _employersList.OrderBy(e => e.LastName);

        public IEnumerable<Vacancy> GetAllVacanciesSorted() => _categories.SelectMany(c => c.Vacancies).OrderBy(v => v.Title);
        

        public IEnumerable<Resume> GetAllResumesSorted() => _categories.SelectMany(c => c.Resumes).OrderBy(r => r.DesiredPosition);
        public IEnumerable<ISearchable> PerformSearch(string keyword, IEnumerable<ISearchable> source)
        {
            return source.Where(item => item.Matches(keyword));
        }

        public IEnumerable<Unemployed> SearchUnemployed(string keyword) => PerformSearch(keyword, _unemployedList).Cast<Unemployed>();
        
        public IEnumerable<Vacancy> SearchVacancies(string keyword) => PerformSearch(keyword, GetAllVacanciesSorted()).Cast<Vacancy>();
    }
}