int[] Werte = new int[5];
Werte[0] = 5;
Werte[1] = 3;
Werte[2] = 8;
Werte[3] = 1;
Werte[4] = 2;

Array.Sort(Werte);
foreach (int wert in Werte)
{
    Console.WriteLine(wert);
}