namespace Training26;

class Program {
   static bool MagicMatrix (int[,] mat, int n) {
      int targetSum = 0;
      for (int i = 0; i < n; i++) {
         targetSum += mat[0, i];
      }
      for (int i = 0; i < n; i++) {
         int rowSum = 0;
         for (int j = 0; j < n; j++) {
            rowSum += mat[i, j];
         }
         if (rowSum != targetSum) {
            return false;
         }
      }

      for (int j = 0; j < n; j++) {
         int colSum = 0;
         for (int i = 0; i < n; i++) {
            colSum += mat[i, j];
         }
         if (colSum != targetSum) {
            return false;
         }
      }
      int d1 = 0;

      for (int i = 0; i < n; i++) {
         d1 += mat[i, i];

      }
      if (d1 != targetSum) return false;

      int d2 = 0;
      for (int i = 0; i < n; i++) {
         d2 += mat[i, n - i - 1];
      }
      if (d2 != targetSum) return false;
      return true;
   }
   static void Main () {
      Console.WriteLine ("enter the no of rows/colums for square matrix:");
      int n = int.Parse (Console.ReadLine ());
      int[,] mat = new int[n, n];

      Console.WriteLine ("Enter the matrix:");
      for (int i = 0; i < n; i++) {
         int[] row = Console.ReadLine ().Split ().Select (int.Parse).ToArray ();
         //row[i] = Console.ReadLine ().Split ().Select (int.Parse).ToArray ();
         //row[i] = Console.ReadLine ().Split ().Select (int.Parse()).ToArray ();
         for (int j = 0; j < n; j++) {
            mat[i, j] = row[j];
         }
      }
      bool ans = MagicMatrix (mat, n);
      Console.WriteLine (ans);
   }
}
