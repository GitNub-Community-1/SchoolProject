using Practice_12_1_2025.entity;

var cities = new List<City>
{
    new City { Id = 1, Name = "Dushanbe" },
    new City { Id = 2, Name = "Moscow" },
    new City { Id = 3, Name = "New York" },
    new City { Id = 4, Name = "Dubai" }
};

var persons = new List<Person>
{
    new Person { Id = 1, Name = "Ali", Age = 20, CityId = 1 },
    new Person { Id = 2, Name = "Umar", Age = 25, CityId = 1 },
    new Person { Id = 3, Name = "Madina", Age = 19, CityId = 2 },
    new Person { Id = 4, Name = "Said", Age = 30, CityId = 2 },
    new Person { Id = 5, Name = "John", Age = 22, CityId = 3 },
    new Person { Id = 6, Name = "Mark", Age = 28, CityId = 3 },
    new Person { Id = 7, Name = "Sam", Age = 40, CityId = 3 },
    new Person { Id = 8, Name = "Rashid", Age = 33, CityId = 4 }
};


var task7 = persons
    .GroupBy(p => p.CityId)
    .Select(s => new { countPeople = s.Count(), cityid = s.Key })
    .OrderByDescending(s => s.countPeople).First();

var city = cities.Where(s => s.Id == task7.cityid).First();

Console.WriteLine($"City Name: {city.Name}, Count of people: {task7.countPeople}");