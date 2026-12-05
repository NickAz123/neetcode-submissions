public class Solution {
    public bool ValidPalindrome(string s) {

        //perform regular palindrome check that clears on regular palindromes
        //on a mismatch, substring each side and send to helper to check substrings. Return false if not a match
    for(int i = 0, j = s.Length - 1; i <= j; i++, j--){
            if(s[i] != s[j]){
                bool leftValid = calcPal(s[i..(j)]);
                bool rightValid = calcPal(s[(i+1)..(j+1)]);

                if(!leftValid && !rightValid){
                    return false;
                }

                return true;
            }
        }

        return true;
    }

    private bool calcPal(string d){
        for(int x = 0, y = d.Length - 1; x <= y; x++, y--){
            if(d[x] != d[y]){
                return false;
            }
        }

        return true;
    }
}