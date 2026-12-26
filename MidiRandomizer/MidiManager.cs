using Melanchall.DryWetMidi.Common;
using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Interaction;
using Note = Melanchall.DryWetMidi.Interaction.Note;

namespace MidiRandomizer
{
    public static class MidiManager
    {
        public const string FileType = "mid";
        public const int TimeDeviationPercent = 5;
        public const int MaxVelocityDeviation = 7;

        public static void RandomizeTimeAndVelocity(long tempo, int timeDeviationPercent, int maxVelocityDeviation)
        {


            Random rnd = new Random();

            var midiFileDirectories = GetMidiFileDirectories();

            foreach (var midiFileDirectory in midiFileDirectories)
            {
                var midiFile = MidiFile.Read(midiFileDirectory);
                var time = 60 / tempo;
                var tempoMap = midiFile.GetTempoMap();
                //long ticksFromMetricLength = LengthConverter.ConvertFrom(TimeSpan., time, tempoMap);

                foreach (var trackChunk in midiFile.GetTrackChunks())
                {
                    using (var notesManager = trackChunk.ManageNotes())
                    {
                        foreach (var note in notesManager.Objects)
                        {
                            int timeDeviation = rnd.Next(GetMaxRndTime(note));
                            int velocityDeviation = rnd.Next(MaxVelocityDeviation);

                            if (IsIncrease(rnd))
                                note.Time += timeDeviation;
                            else if (note.Time >= timeDeviation)
                                note.Time -= timeDeviation;

                            if (IsIncrease(rnd) && (int)note.Velocity + velocityDeviation <= 127)
                                note.Velocity = (SevenBitNumber)((int)note.Velocity + velocityDeviation);
                            else if ((int)note.Velocity >= velocityDeviation)
                                note.Velocity = (SevenBitNumber)((int)note.Velocity - velocityDeviation);
                        }
                    }
                }

                midiFile.Write($"{midiFileDirectory} {TimeDeviationPercent}%.{FileType}", true);
            }
        }

        private static int GetMaxRndTime(Note note) => Convert.ToInt32(note.EndTime - note.Time) * TimeDeviationPercent / 100;

        private static bool IsIncrease(Random rnd) => rnd.Next(100) < 50;

        private static List<string> GetMidiFileDirectories()
            => Directory.EnumerateFiles(Directory.GetCurrentDirectory(), $"*.{FileType}", SearchOption.AllDirectories).ToList();
    }
}