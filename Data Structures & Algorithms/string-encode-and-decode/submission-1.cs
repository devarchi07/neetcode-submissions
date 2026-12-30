public class Solution {

    public string Encode(IList<string> strs) {
        string encoded_string ="";
        for ( int i =0 ; i< strs.Count; i++)
        {
            int len = strs[i].Length;
            string newStr=len.ToString()+"#"+strs[i];
            encoded_string=encoded_string+newStr;
        }
        return encoded_string;
    }

    public List<string> Decode(string s) {
        List<string> finalStr = new List<string>();
        int i = 0;
        while (i < s.Length) {
            int delimiterIndex = s.IndexOf('#', i);
            int length = int.Parse(s.Substring(i, delimiterIndex - i));
            string str = s.Substring(delimiterIndex + 1, length);
            finalStr.Add(str);
            i = delimiterIndex + 1 + length;
        }
        return finalStr;
   }
}