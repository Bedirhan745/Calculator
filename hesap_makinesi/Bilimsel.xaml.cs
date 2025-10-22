//using System.Threading;
using Microsoft.Maui.Graphics.Text;
using System;
using System.Text.RegularExpressions;

namespace hesap_makinesi;

public partial class Bilimsel : ContentPage
{
    public Bilimsel()
    {
        InitializeComponent();
    }
    bool operatorFlag = false;
    bool degFlag = false;
    bool equalFlag = false;

    Queue<string> priority = new();
    Queue<string> procces = new();
    double temp2 = 0;
    double temp = 0;
    private void NumClicked(object sender, EventArgs e)
    {
        var btn = (Button)sender;

        if (equalFlag == true)
        {

            WriteHistory();
            MakePassiveEqual();
            operatorFlag = false;
            lblCurrent.Text = "0";
        }




        if (OperatorControl() == true || operatorFlag == true)
        {


            operatorFlag = true;
            string str = btn.Text;
            DinamicResult(str);

        }
        else if (operatorFlag == false)
        {
            ActiveResult();


            var str = lblCurrent.Text + btn.Text;
            double.TryParse(str, out double value);

            lblCurrent.Text = value.ToString();
            ShowResult(value.ToString());
            if (value >= 999999999999999999)
            {
                lblCurrent.Text = "Error";
                lblResult.Text = "Error";
                Mistake(1); // number 1: Error: Bound of Exception


            }


        }

    }
    public bool OperatorControl()
    {
        char lastChar = lblCurrent.Text[lblCurrent.Text.Length - 1];
        if (lastChar == '+' || lastChar == '-' || lastChar == 'x' || lastChar == '÷' || lastChar == '\u221A')
        {

            return true;
        }
        else
        {
            return false;
        }

    }

    private void DinamicResult(string str) // str = + - * / gibi karakterlerden sonra gelen ikinci bir numerik sayý (buton olduðu için her bir str string tek bir rakam içeriyor yani char gibi çalýþýyor ama string türünde)
    {
        
        ActiveResult();
        lblCurrent.Text = lblCurrent.Text + str;
        UpdateResult(lblCurrent.Text);

    }

    private void UpdateResult(string str) // 56+71+8+5-2x2÷4x2÷2-7x2
    {
        

        str = str.Replace("÷", "/");


        //  string hafiza = "";
        var matches = Regex.Matches(str, @"(\d+(?:\u221A\d+)*(?:[x/]\d*(?:\u221A\d+)*)*|[+\-])"); // 56  +  71   +   8  +   5   - (2x2÷4x2÷2)   -    (7x2)

        

        foreach (Match match in matches)
        {


            if (string.IsNullOrEmpty(match.Value))
                continue;

            string item = match.Value;
            


            if (item.Contains('x') || item.Contains('/') || item.Contains("\u221A")) // 2x2÷4x2÷2          7x2
            {


                double a = Cikart(item);
                procces.Enqueue(a.ToString());

                continue;

            }
            else
            {

                procces.Enqueue(item);
                continue;
            }



        }

        while (procces.Count > 0)
        {
            string proccesEleman = procces.Dequeue();
             
            if (proccesEleman.Equals("+"))
            {
                ActiveHistory();
                lblHistory.Text = "" + proccesEleman;
                temp2 = Add(temp2, double.Parse(procces.Dequeue()));
                ShowResult(temp2.ToString());
                continue;


            }
            else if (proccesEleman.Equals("-"))
            {
                temp2 = Sub(temp2, double.Parse(procces.Dequeue()));
                ShowResult(temp2.ToString());
                continue;

            }
            else
            {
                temp2 = double.Parse(proccesEleman);
                continue;

            }
        }





    }

    private double Cikart(string item)
    {



        var elemans = Regex.Matches(item, @"(\d+(?:\u221A+\d+)*|[x/])");

        foreach (Match eleman in elemans)  //  2   x   2   ÷   4   x   2   ÷   2
        {


            if (eleman.Value.Contains("\u221A"))
            {
                string b = eleman.Value;
               

                double a = KarekokCoz(b);
                priority.Enqueue(a.ToString());

                continue;

            }
            else
                priority.Enqueue(eleman.Value);




        }

        string priorityElemean = "";
        while (priority.Count > 0)
        {
            priorityElemean = priority.Dequeue();

            if (priorityElemean.Contains("x")) // dikkat equal mý contains mi
            {
                temp = Carp(temp, double.Parse(priority.Dequeue()));
                ShowResult(temp.ToString());
                continue;

            }
            else if (priorityElemean.Contains("/")) //dikkat
            {
                temp = Bol(temp, double.Parse(priority.Dequeue()));
                ShowResult(temp.ToString());
                continue;

            }
            else
            {
                temp = double.Parse(priorityElemean);
                continue;
            }




        }
        return temp;

    }
    private double Add(double a, double b)
    {
        return a + b;
    }
    private double Sub(double a, double b)
    {
        return a - b;
    }
    private double Carp(double a, double b)
    {
        return a * b;
    }
    private double Bol(double a, double b)
    {
        return a / b;
    }

    private async void Mistake(int a)
    {



        switch (a)
        {

            case 1:
                lblCurrent.Text = "Error: Bound of Exception";
                await Task.Delay(500);
                Trash();
                break;


        }


    }

    private void ActiveResult()
    {
        lblResult.IsVisible = true;
    }
    private void PassiveResult()
    {
        lblResult.IsVisible = false;
    }

    private void TrashClicked(object sender, EventArgs e)
    {
        Trash();
    }
    private void Trash()
    {
        lblCurrent.Text = "0";
        lblHistory.Text = "0";
        lblResult.Text = "= ";
        PassiveResult();
        PassiveHistory();
        MakePassiveEqual();
        operatorFlag = false;

    }
    private void PassiveHistory()
    {
        lblHistory.IsVisible = false;
    }
    private void ActiveHistory()
    {
        lblHistory.IsVisible = true;
    }

    private void ShowResult(string result)
    {
        lblResult.Text = "= " + result;
    }

    private void OperatorClicked(object sender, EventArgs e)  // 2 x 2 / 7 + 5 - 8 + 9        // 95874
    {
        var btn = (Button)sender;
        char lastChar = lblCurrent.Text[lblCurrent.Text.Length - 1];
        if (lastChar == '+' || lastChar == '-' || lastChar == 'x' || lastChar == '÷')
        {

            lblCurrent.Text = lblCurrent.Text.Substring(0, lblCurrent.Text.Length - 1) + btn.Text;
        }
        else
        {
            if (equalFlag == true)
            {
                string result = MakePassiveEqual();
                WriteHistory();


                lblCurrent.Text = result + btn.Text;


            }
            else
            {
                lblCurrent.Text = lblCurrent.Text + btn.Text;
            }

        }




    }

    private void EqualClicked(object sender, EventArgs e)
    {



        lblResult.StyleClass = new[] { "ResultButtonEnable" };
        lblCurrent.StyleClass = new[] { "CurrentButtonPassive" };

        equalFlag = true;


    }
    private string MakePassiveEqual()
    {
        equalFlag = false;
        lblResult.StyleClass = new[] { "ResultButtonDisable" };
        lblCurrent.StyleClass = new[] { "CurrentButtonActive" };
        string[] answer = lblResult.Text.Split(' ');
        return answer[1];



    }

    private void WriteHistory()
    {
        lblHistory.Text += "\n" + lblCurrent.Text + "\n" + lblResult.Text;
        ActiveHistory();
    }
    private void TrigonometriClicked(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        string name = btn.Text;

        switch (name)
        {
            case "sin":
                // sin iþlemi
                lblResult.Text = Math.Sin(Math.PI / 2).ToString();
                break;

            case "cos":
                lblResult.Text = Math.Cos(Math.PI / 3).ToString();
                break;

            case "tan":
                lblResult.Text = Math.Tan(Math.PI / 4).ToString();
                break;

            default:
                lblResult.Text = "Bilinmeyen iþlem";
                break;
        }
    }




    private void degFlagOP(object sender, EventArgs e)
    {
        if (degFlag == false)
        {
            degFlag = true;
            degFlagButton.TextColor = Colors.Gray; // "#ADADAD" yerine Colors.Gray
        }
        else
        {
            degFlag = false;
            degFlagButton.TextColor = Color.FromArgb("#ADADADB0");
        }


    }

    private void KarekokClicked(object sender, EventArgs e)
    {
        if (equalFlag == true)
        {
            string result = MakePassiveEqual();
            WriteHistory();
            lblCurrent.Text = result + "\u221A";

        }
        else if (lblCurrent.Text.Equals("0"))
            lblCurrent.Text = "1";

        lblCurrent.Text += "\u221A";
    }


    private double KarekokCoz(string str)
    {

       


        string[] num = str.Split("\u221A");

        
        //  double[] num = numStr.Select(double.Parse).ToArray();
        //  double answer = double.Parse(num[0]) * Math.Sqrt(double.Parse(num[1]));
        double answer = 1;
        double temp = 0;
      //  ActiveHistory();
     //   lblHistory.Text = num[1] + "-" + num[0] +"-- " + str;
        for (int i = num.Length - 1; i >= 0; i--)
        {
            if (i > 0)
            {

                if (num[i] == "")
                {

                    temp = Math.Sqrt(temp);


                    if (num[i - 1] == "")
                    {

                        continue;

                    }
                    else
                    {
                        answer *= temp;
                    }


                }
                else
                {


                    temp = Math.Sqrt(double.Parse(num[i]));
                   
                    if (num[i - 1] == "")
                    {

                        continue;

                    }
                    else
                    {
                        answer *= temp;
                    }


                }
            }
            else
            {
                if (num[i] == "")
                {

                    answer *= temp;
                    

                }
                else
                {

                    answer *= double.Parse(num[i]);
                    //  answer *= temp;
                }
            }
        }


        //   lblHistory.Text = answer.ToString();
       
        ShowResult(answer.ToString());
        return answer;
    }

    private void UsAlClicked(object sender, EventArgs e)
    {
        int a = 2 ^ 1;
        ActiveHistory();
        lblHistory.Text = a.ToString();
    }
}