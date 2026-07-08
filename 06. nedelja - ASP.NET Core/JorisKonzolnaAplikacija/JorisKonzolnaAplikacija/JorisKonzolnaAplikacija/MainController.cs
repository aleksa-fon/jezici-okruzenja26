using JorisKonzolnaAplikacija.Modeli;
using JorisKonzolnaAplikacija.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JorisKonzolnaAplikacija
{
    public class MainController
    {
        public void Start(IServiceProvider serviceProvider)
        {
            while (true)
            {
                Console.WriteLine("Unesite broj:");
                Console.WriteLine("1. Pregled studenata");
                Console.WriteLine("2. Dodavanje studenta");
                Console.WriteLine("3. Kraj");
                int broj = int.Parse(Console.ReadLine());

                if (broj == 1)
                {
                    Console.WriteLine("Prikaz studenata");
                    var studentRepository = serviceProvider.GetRequiredService<IStudentRepository>();
                    List<Student> students = studentRepository.VratiStudente();
                    foreach (Student s in students)
                        Console.WriteLine(s.Ime + " " + s.Prezime + " " + s.Espb);
                }
                else if (broj == 2)
                {
                    Console.WriteLine("Unesi ime:");
                    string ime = Console.ReadLine();

                    Console.WriteLine("Unesi prezime:");
                    string prezime = Console.ReadLine();

                    Console.WriteLine("Unesi espb:");
                    int espb = int.Parse(Console.ReadLine());

                    Student s = new Student();
                    s.Ime = ime;
                    s.Prezime = prezime;
                    s.Espb = espb;

                    var studentRepository = serviceProvider.GetRequiredService<IStudentRepository>();
                    studentRepository.DodajStudenta(s);
                    //students.Add(s);
                }
                else if (broj == 3)
                {
                    Console.WriteLine("Kraj");
                    break;
                }
                else
                {
                    Console.WriteLine("Nevalidan unos. Pokusajte ponovo...");
                }
            }
        }
    }
}
