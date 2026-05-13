using System;

namespace ConsoleApp4
{

    public class Stat
    {
        public float Current;
        public float Max;

        public Stat(float max)
        {
            Max = max;
            Current = max;
        }

        public void ChangeCurrent(float amount)
        {
            Current += amount;

            // Якщо стало більше максимуму — обрізаємо до максимуму
            if (Current > Max) Current = Max;

            // Якщо стало менше нуля — обрізаємо до нуля
            if (Current < 0) Current = 0;
        }

        public void ChangeMax(float newMax)
        {
            Max = newMax;
            if (Current > Max) Current = Max;
        }
    }
}