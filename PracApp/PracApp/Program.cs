using System;

class PracApp
{
    static void AnalyzeMarks(int Originalmark, ref int bonusmarks, out string grade)
    {
        int total = Originalmark + bonusmarks;
        if (Originalmark < 40)
        {
            bonusmarks += 5;  
            total = Originalmark + bonusmarks;
        }
        if (total >= 90)
            grade = "A+";
        else if (total >= 75 && total<90)
            grade = "A";
        else if (total >= 60 && total<75)
            grade = "B+";
        else if (total >= 50 && total<60)
            grade = "B";
        else
            grade = "C";
    }

    static void Main()
    {
        int original = 35;
        int bonus = 5;
        string grade;
        AnalyzeMarks(original, ref bonus, out grade);        
        Console.WriteLine("The grade scored by the student is"+" "+grade+" "+"bonus marks addes"+" "+bonus);
    }
}

