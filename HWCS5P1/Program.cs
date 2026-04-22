using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS5P1 {
    class Program {
        static void Main(string[] args) {
            string fullName1, dateOfSubmissionDocuments1, fullName2, dateOfSubmissionDocuments2;
            double averageCertificateScore1, personalAchivementsScore1, averageCertificateScore2, personalAchivementsScore2;

            Console.Write("Введите ФИО\n>>: ");
            fullName1 = Console.ReadLine();
            Console.Write("Введите среднеий балл аттестата\n>>: ");
            averageCertificateScore1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите баллы за личные достижения\n>>: ");
            personalAchivementsScore1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите дату подачи документов\n>>: ");
            dateOfSubmissionDocuments1 = Console.ReadLine();
            Applicant ap1 = new Applicant(fullName1, averageCertificateScore1, personalAchivementsScore1, dateOfSubmissionDocuments1);

            Console.Write("\nВведите ФИО\n>>: ");
            fullName2 = Console.ReadLine();
            Console.Write("Введите среднеий балл аттестата\n>>: ");
            averageCertificateScore2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите баллы за личные достижения\n>>: ");
            personalAchivementsScore2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите дату подачи документов\n>>: ");
            dateOfSubmissionDocuments2 = Console.ReadLine();
            Applicant ap2 = new Applicant(fullName2, averageCertificateScore2, personalAchivementsScore2, dateOfSubmissionDocuments2);

            Console.Write($"\nФИО: {ap1.FullName}\nCреднеий балл аттестата: {ap1.AverageCertificateScore}\nБаллы за личные достижения: {ap1.PersonalAchivementsScore}\nДата подачи документов: {ap1.DateOfSubmissionDocuments}\n\nИтог прохождения: {Admission.IsPass(ap1)}\n\n");
            Console.Write($"ФИО: {ap2.FullName}\nCреднеий балл аттестата: {ap2.AverageCertificateScore}\nБаллы за личные достижения: {ap2.PersonalAchivementsScore}\nДата подачи документов: {ap2.DateOfSubmissionDocuments}\n\nИтог прохождения: {Admission.IsPass(ap2)}\n\n");

            if (ap1 > ap2) {
                Console.Write($"{ap1.FullName} лучше чем {ap2.FullName}");
            }
            if (ap1 < ap2) {
                Console.Write($"{ap1.FullName} хуже чем {ap2.FullName}");
            }

            Console.ReadKey();
        }
    }
}
