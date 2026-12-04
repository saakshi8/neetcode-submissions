public class Solution {
    public bool IsAnagram(string s, string t) {
      char[] c1=s.ToCharArray();
      Array.Sort(c1);
      string n1=new string(c1);

      char[] c2=t.ToCharArray();
      Array.Sort(c2);
      string n2= new string(c2);
      if(n1.Equals(n2))
      {
        return true;
      }
      else 
      {
        return false;
      }
    }
}
