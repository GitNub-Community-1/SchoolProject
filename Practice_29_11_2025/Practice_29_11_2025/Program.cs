using Practice_29_11_2025.Entity;

List<City> cities = new List<City>
{
    new City { Id = 1, Name = "Москва" },
    new City { Id = 2, Name = "Санкт-Петербург" },
    new City { Id = 3, Name = "Казань" },
    new City { Id = 4, Name = "Екатеринбург" },
    new City { Id = 5, Name = "Новосибирск" },
    new City { Id = 6, Name = "Самара" },
    new City { Id = 7, Name = "Омск" },
    new City { Id = 8, Name = "Челябинск" },
    new City { Id = 9, Name = "Уфа" },
    new City { Id = 10, Name = "Волгоград" }
};


List<Person> peoples = new List<Person>
{
    new Person { Id = 1, Name = "Али", Age = 25, CityId = 1 },
    new Person { Id = 2, Name = "Магомед", Age = 32, CityId = 3 },
    new Person { Id = 3, Name = "Фатима", Age = 19, CityId = 2 },
    new Person { Id = 4, Name = "Ибрагим", Age = 28, CityId = 5 },
    new Person { Id = 5, Name = "Амина", Age = 22, CityId = 1 },
    new Person { Id = 6, Name = "Расул", Age = 35, CityId = 4 },
    new Person { Id = 7, Name = "Зарина", Age = 27, CityId = 6 },
    new Person { Id = 8, Name = "Саид", Age = 41, CityId = 8 },
    new Person { Id = 9, Name = "Марьям", Age = 30, CityId = 10 },
    new Person { Id = 10, Name = "Умар", Age = 23, CityId = 7 }
};
//Task 1
var peopleFour = peoples.Select(p=> p.Name.Length > 4);

// Task 2
  var youngestInCities = peoples
      .GroupBy(p => p.CityId)
      .Select(g => g.OrderBy(p => p.Age).First())
      .ToList();
  
  foreach (var person in youngestInCities)
  {
      var cityName = cities.First(c => c.Id == person.CityId).Name;
      Console.WriteLine($"{person.Name} is the youngest in {cityName} at age {person.Age}");
  }
  
  // Task 3ж
  var cityResidentWithAverage = cities
      .Select(x =>
          new
          {
              CityName = x.Name,
              Residents = peoples
                  .Where(p => p.CityId == x.Id)
                  .ToList(),
              AverageAge = peoples
                  .Any(p => p.CityId == x.Id) 
                  ? peoples
                      .Where(p => p.CityId == x.Id)
                      .Average(p => p.Age) 
                  : 0
          });
  foreach (var city in cityResidentWithAverage)
  {
      Console.WriteLine($"City: {city.CityName}, Average Age: {city.AverageAge}");
      foreach (var resident in city.Residents)
      {
          Console.WriteLine($" - {resident.Name}, Age: {resident.Age}");
      }
  }
  
  
  //Task 4
  var joinPeopleCities = peoples.Join();