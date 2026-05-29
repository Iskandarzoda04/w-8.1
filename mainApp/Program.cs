using System.Data;
using Domain;

var students = new List<Student>
{
    new Student { Id = 1, FirstName = "Ali", LastName = "Valiyev", Age = 20, Gender = "Male", Status = "Active", DateOfStart = new DateTime(2023,1,10), DateOfFinish = new DateTime(2024,1,10) },
    new Student { Id = 2, FirstName = "Madina", LastName = "Karimova", Age = 21, Gender = "Female", Status = "Active", DateOfStart = new DateTime(2022,9,1), DateOfFinish = new DateTime(2023,9,1) },
    new Student { Id = 3, FirstName = "John", LastName = "Doe", Age = 19, Gender = "Male", Status = "InActive", DateOfStart = new DateTime(2021,5,1), DateOfFinish = new DateTime(2022,5,1) },
    new Student { Id = 4, FirstName = "Sara", LastName = "Aliyeva", Age = 22, Gender = "Female", Status = "Active", DateOfStart = new DateTime(2023,3,15), DateOfFinish = new DateTime(2024,3,15) },
    new Student { Id = 5, FirstName = "Rustam", LastName = "Raidov", Age = 23, Gender = "Male", Status = "InActive", DateOfStart = new DateTime(2020,7,1), DateOfFinish = new DateTime(2021,7,1) }
};

//task1
//var student = students.Where(emp => emp.Gender == "Male");
//
//foreach (var st in student)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Gender}");
//}

//query
//var males =
//    from s in students
//    where s.Gender == "Male"
//    select s;
//
//    foreach (var st in males)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Gender}");
//}

//task2
//var student = students.Where(emp => emp.Status == "InActive");
//
//foreach (var st in student)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Status}");
//}

//quere
//var status = from s in students
//where s.Status == "InActive"
//select s;
//
//    foreach (var st in status)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Status}");
//}

//task3
//var studentAge = students.Where(emp => emp.Age < 2000);
//
//foreach (var st in studentAge)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Age}");
//}

//quere
//var status = from s in students
//where s.Age > 2000
//select s;
//
//    foreach (var st in status)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Age}");
//}


//task4
//var studentAge = students.Where(emp => emp.Age > 20);
//
//foreach (var st in studentAge)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Age}");
//}


//quere
//var status = from s in students
//where s.Age > 20
//select s;
//
//    foreach (var st in status)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Age}");
//}

//task 5
//var studentAge = students.Where(emp => emp.Age == 16);
//
//foreach (var st in studentAge)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Age}");
//}

//quere
//var status = from s in students
//where s.Age == 16
//select s;
//
//    foreach (var st in status)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Age}");
//}



//task 6
//var studentAge = students.Where(emp => emp.Age >= 18);
//
//foreach (var st in studentAge)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Age}");
//}

//quere
//var status = from s in students
//where s.Age >= 18
//select s;
//
//    foreach (var st in status)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Age}");
//}

//task 7
//var student = students.Where(emp => emp.FirstName.StartsWith("A") ||emp.FirstName.StartsWith("I"));
//foreach (var st in student)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName}");
//}

//quere
//var student =
//    from s in students
//    where s.FirstName.StartsWith("A") || s.FirstName.StartsWith("I")
//    select s;
//
//foreach (var st in student)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName}");
//}


//task8
//var student = students.Where(emp =>
//    emp.FirstName[0] == emp.LastName[0]);
//
//foreach (var st in student)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName}");
//}

//query
//var student =
//    from st in students
//    where st.FirstName[0] == st.LastName[0]
//    select st;
//
//foreach (var st in student)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName}");
//}

//task9
//var students1 = students.Where(emp => emp.Age >= 18);
//
//foreach (var st in students1)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Age}");
//}

//quere
//var status = from s in students
//where s.Age >= 18
//select s;
//
//    foreach (var st in status)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Age}");
//}

//task10
//var result = students.Where(s =>s.Gender != "Female" ||  (s.DateOfFinish - s.DateOfStart).TotalDays > 365 * 2 || s.Age < 16);
//
//foreach (var st in result)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Age}");
//}


//query
//var result =
//    from s in students
//    where s.Gender != "Female"
//    || (s.DateOfFinish - s.DateOfStart).TotalDays > 365 * 2
//    || s.Age < 16
//    select s;
//
//foreach (var st in result)
//{
//    Console.WriteLine($"{st.FirstName} {st.LastName} - {st.Age}");
//}