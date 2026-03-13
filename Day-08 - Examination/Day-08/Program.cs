using Day_08;

Subject csharpSubject = new Subject(1, "C# Programming");
Subject sqlSubject = new Subject(2, "SQL Databases");

Student ziad = new Student(1, "Ziad Hany");
Student mohammed = new Student(2, "Mohamed Ali");
Student omar = new Student(3, "Omar Mahmoud");

QuestionList practiceQuestions = new QuestionList("practice_exam_log.txt");


TrueFalseQuestion q1 = new TrueFalseQuestion("Question 1", "In C#, a method can have multiple parameters.", 5);

q1.CorrectAnswers.Add(1);

practiceQuestions.Add(q1);

ChooseOneQuestion q2 = new ChooseOneQuestion("Question 2", "Which keyword is used to inherit a class in C#?", 10);

q2.AnswerList.AddAnswer(new Answer(1, "implements"));
q2.AnswerList.AddAnswer(new Answer(2, "extends"));
q2.AnswerList.AddAnswer(new Answer(3, "base"));
q2.AnswerList.AddAnswer(new Answer(4, ":"));

q2.CorrectAnswers.Add(4);

practiceQuestions.Add(q2);

ChooseAllQuestion q3 = new ChooseAllQuestion("Question 3", "Which of the following are loops in C#?", 15);

q3.AnswerList.AddAnswer(new Answer(1, "for"));
q3.AnswerList.AddAnswer(new Answer(2, "while"));
q3.AnswerList.AddAnswer(new Answer(3, "foreach"));
q3.AnswerList.AddAnswer(new Answer(4, "repeat"));

q3.CorrectAnswers.Add(1);
q3.CorrectAnswers.Add(2);
q3.CorrectAnswers.Add(3);

practiceQuestions.Add(q3);

QuestionList finalQuestions = new QuestionList("final_exam_log.txt");

TrueFalseQuestion fq1 = new TrueFalseQuestion("Question 1", "The WHERE clause in SQL is used to filter records.", 10);

fq1.CorrectAnswers.Add(1);

finalQuestions.Add(fq1);

ChooseOneQuestion fq2 =
    new ChooseOneQuestion("Question 2", "Which SQL command is used to remove a table from the database?", 10);
fq2.AnswerList.AddAnswer(new Answer(1, "DELETE"));
fq2.AnswerList.AddAnswer(new Answer(2, "REMOVE"));
fq2.AnswerList.AddAnswer(new Answer(3, "DROP"));
fq2.AnswerList.AddAnswer(new Answer(4, "CLEAR"));
fq2.CorrectAnswers.Add(3);
finalQuestions.Add(fq2);

PracticeExam practiceExam = new PracticeExam(30, 3, csharpSubject);
practiceExam.Questions = practiceQuestions;

FinalExam finalExam = new FinalExam(60, 2, sqlSubject);
finalExam.Questions = finalQuestions;

practiceExam.OnExamStarting += ziad.OnExamStarted;
practiceExam.OnExamStarting += mohammed.OnExamStarted;
practiceExam.OnExamStarting += omar.OnExamStarted;

finalExam.OnExamStarting += ziad.OnExamStarted;
finalExam.OnExamStarting += mohammed.OnExamStarted;

Console.WriteLine("select exam Type :");
Console.WriteLine("1. Practice Exam C#");
Console.WriteLine("2. Final Exam SQL");
Console.Write("\n Enter your choice 1 or 2: ");

string choice = Console.ReadLine() ?? "1";

Console.WriteLine();

if (choice == "1")
{
    practiceExam.StartExam();
    Console.WriteLine();
    practiceExam.ShowExam();
}
else if (choice == "2")
{
    finalExam.StartExam();
    Console.WriteLine();
    finalExam.ShowExam();
}