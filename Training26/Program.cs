namespace Training26;

class Program {
   static bool ValidParenthesis (string s) {

      Stack<int> st = new Stack<int> ();
      for (int i = 0; i < s.Length; i++) {
         if (s[i] == '(') {
            st.Push (')');
         } else if (s[i] == '[') {
            st.Push (']');
         } else if (s[i] == '{') {
            st.Push ('}');
         } else if (st.Count != 0 && st.Peek () != s[i]) {
            return false;
         } else {
            st.Pop ();
         }

      }
      return st.Count == 0;
   }

   static void Main () {
      Console.WriteLine ("Enter the string:");
      String ch = Console.ReadLine ();
      bool ans = ValidParenthesis (ch);
      Console.WriteLine (ans);
   }
}
