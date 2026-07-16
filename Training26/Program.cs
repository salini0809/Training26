namespace Training26;

class Program {
   static List<int> FuncTemp (int[] temp) {
      int n = temp.Length;

      List<int> ans = new List<int> ();
      int i = 0;
      int j = 1;
      while (i < n && j < n) {
         if (temp[j] >= temp[i]) j++;
         else if (temp[j] < temp[i]) {
            ans[i] = j - i;
            i++;
         }
      }
      if (j >= n && i < n) ans[i] = 0;
      return ans;
   }
   static void Main () {
      Console.WriteLine ("enter the no of days:");
      int n = int.Parse (Console.ReadLine ());
      Console.WriteLine ("enter the temperatures:");
      int[] temp = Console.ReadLine ().Split ().Select (int.Parse).ToArray ();
      List<int> ans = FuncTemp (temp);
      for (int i = 0; i < n; i++) {
         Console.WriteLine (ans[i]);
      }

   }
}
