namespace Record;

public static class Helper
{
      public static double MyCustomPowMethod(double num, double pow)
      {

            double sum = 1;
            for (int i = 0; i < pow; i++)
            {
                  sum *= num;
            }
            return sum;
      }
      //Helper.MyCustomPowMethodExtension(2,4)
      //double num = 2;
      //num.MyCustomPowMethodExtension(4)
      public static double MyCustomPowMethodExtension(this double num, double pow)
      {
            double sum = 1;
            for (int i = 0; i < pow; i++)
            {
                  sum *= num;
            }
            return sum;
      }

      public static bool IsLongerThan(this string str, int length)
      {
            return str.Length > length;
      }
}