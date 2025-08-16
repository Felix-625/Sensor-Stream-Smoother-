using System;
using System.Collections.Generic;
using System.Linq;

namespace SensorStreamSmoother
{
    class SensorStream
    {
        public List<float> Readings { get; private set; }
        public int Window { get; private set; }
        public float Threshold { get; private set; }

        public SensorStream(List<float> readings, int window, float threshold)
        {
            if (window <= 0) throw new ArgumentException("Window size must be > 0.");
            if (window > readings.Count) throw new ArgumentException("Window cannot exceed number of readings.");

            Readings = readings;
            Window = window;
            Threshold = threshold;
        }

        // Compute moving average
        public List<float> MovingAverage()
        {
            List<float> smoothed = new List<float>();
            for (int i = 0; i < Readings.Count; i++)
            {
                int start = Math.Max(0, i - Window + 1);
                var windowSlice = Readings.Skip(start).Take(i - start + 1);
                smoothed.Add(windowSlice.Average());
            }
            return smoothed;
        }

        // Detect spikes where |reading - smoothed| > threshold
        public List<int> DetectSpikes()
        {
            var smoothed = MovingAverage();
            List<int> spikes = new List<int>();
            for (int i = 0; i < Readings.Count; i++)
            {
                if (Math.Abs(Readings[i] - smoothed[i]) > Threshold)
                {
                    spikes.Add(i);
                }
            }
            return spikes;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Sample data
            List<float> readings = new List<float> { 10, 12, 11, 50, 13, 12, 11, 60, 12 };
            int window = 3;
            float threshold = 15f;

            SensorStream stream = new SensorStream(readings, window, threshold);

            var smoothed = stream.MovingAverage();
            var spikes = stream.DetectSpikes();

            Console.WriteLine("Index | Reading | Smoothed | Spike?");
            for (int i = 0; i < readings.Count; i++)
            {
                string flag = spikes.Contains(i) ? "YES" : "NO";
                Console.WriteLine($"{i,5} | {readings[i],7} | {smoothed[i],8:F2} | {flag}");
            }
        }
    }
}

