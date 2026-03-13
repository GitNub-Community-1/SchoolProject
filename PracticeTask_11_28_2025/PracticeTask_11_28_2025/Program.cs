using PracticeTask_11_28_2025.Entity;

List<Person> persons = new List<Person>();

var list = persons.Select(x=> new{PersonName = x.Name, PersonAge = x.Age}).Where(x=> x.PersonAge > 25);

var liSt = persons.OrderBy(x=> x.Age).ThenBy(x=> x.Name).ToList();

var LiSt =  