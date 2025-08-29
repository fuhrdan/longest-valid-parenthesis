//*****************************************************************************
//** 32. Longest Valid Parentheses                                  leetcode **
//*****************************************************************************
//** Parentheses dance in tangled pairs,                                     **
//** Some fall apart, but balance repairs.                                   **
//** Count left and right from both the sides,                               **
//** The longest match is where truth resides.                               **
//*****************************************************************************


int longestValidParentheses(char* s) {
    int len = strlen(s);
    int left = 0, right = 0;
    int longest = 0;

    for(int i = 0; i < len; i++)
    {
//        printf("s[%d] = %c, cout = %d\n",i,s[i],longest);
        if(s[i] == '(') left++;
        else right++;

        if(left == right)
        {
            if(2 * right > longest)
                longest = 2 * right;
        }
        else if(right > left)
        {
            left = right = 0;
        }
    }

    left = right = 0;
    for(int i = len - 1; i >= 0; i--)
    {
        if(s[i] == '(') left++;
        else right++;

        if(left == right)
        {
            if(2 * left > longest)
                longest = 2 * left;
        }
        else if(left > right)
        {
            left = right = 0;
        }
    }

    return longest;
}