// Константы для расчёта стипендии и оставшихся недель обучения
const double MinScholarshipGrade = 4.0;
const int TotalWeeks = 18;

// Основные данные студента
string fullName = "Бобылев Вячеслав Олегович";
string group = "ИСП-253";
string specialty = "09.02.07";
int course = 1;
int passedWeeks = 2;

// Оценки за три работы
double grade1 = 4.0;
double grade2 = 5.0;
double grade3 = 4.0;

// Вычисление среднего балла, права на стипендию и остатка недель
double averageScore = (grade1 + grade2 + grade3) / 3.0;
bool hasScholarship = averageScore >= MinScholarshipGrade;
int weeksLeft = TotalWeeks - passedWeeks;

// Вывод оформленной визитной карточки
Console.WriteLine("==========================================");
Console.WriteLine("        ВИЗИТНАЯ КАРТОЧКА СТУДЕНТА        ");
Console.WriteLine("==========================================");
Console.WriteLine($"ФИО:           {fullName}");
Console.WriteLine($"Группа:        {group}");
Console.WriteLine($"Курс:          {course}");
Console.WriteLine($"Специальность: {specialty}");
Console.WriteLine();
Console.WriteLine($"Средний балл за 3 работы: {averageScore:F2}");
Console.WriteLine($"Стипендия положена (>= {MinScholarshipGrade:F1}): {hasScholarship}");
Console.WriteLine();
Console.WriteLine($"Учебных недель осталось в семестре: {weeksLeft}");
Console.WriteLine("==========================================");
