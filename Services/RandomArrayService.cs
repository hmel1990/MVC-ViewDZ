namespace MVC_ViewDZ.Services
{
    public class RandomArrayService
    {
        private Random random = new Random();
        public int [] GetRandomArray ()
        {
            int[] randomArray = new int[10];
            for (int i = 0; i < randomArray.Length; i++)
            {
                randomArray[i] = random.Next(1, 101);
            }
            return randomArray;
        }
    }
}
