namespace MidiRandomizer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            long tempo = 0;
            int timeDeviationPercent = 0;
            int maxVelocityDeviation = 0;

            InitParameters(ref tempo, ref timeDeviationPercent, ref maxVelocityDeviation);

            Console.WriteLine("Randomizing is started!");
            MidiManager.RandomizeTimeAndVelocity(tempo, timeDeviationPercent, maxVelocityDeviation);
            Console.WriteLine("Done!");
        }
        
        static void InitParameters(ref long tempo, ref int timeDeviationPercent, ref int maxVelocityDeviation)
        {
            Console.WriteLine("Hello! Enter Tempo");
            tempo = long.Parse(Console.ReadLine());

            Console.WriteLine("Enter Time Deviation Percent (Recommended value = 5)");
            timeDeviationPercent = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Hello! Enter 1 to randomize time and velocity of all notes (Recommended value = 7)");
            maxVelocityDeviation = Convert.ToInt32(Console.ReadLine());
        }
    }
}