public class Solution {
    public bool Exist(char[][] board, string word) {
        if(board.Length == 0  || string.IsNullOrEmpty(word)) return false;
        for(var i = 0 ; i < board.Length; i++)
        {
            for(var j=0; j < board[0].Length; j++){
                if(DFS(0,i,j, board, word))
                {
                    return true;
                }
            }
        }
        return false;
    }

    public bool DFS(int startIndexCheck, int i, int j, char[][] board, string word)
    {
        if(startIndexCheck == word.Length) return true;
        if(i < 0 || j <0 || i >= board.Length || j >= board[0].Length || board[i][j] == '#')
        {
            return false;
        }

        if(board[i][j] != word[startIndexCheck]){
            return false;
        }
        var temp = board[i][j];
        board[i][j] = '#';
        startIndexCheck += 1;
        var right =  this.DFS(startIndexCheck, i+1, j, board, word);
        var left = this.DFS(startIndexCheck,i-1, j, board, word);
        var bottom = this.DFS(startIndexCheck, i, j-1, board, word);
        var top =this.DFS(startIndexCheck,i, j+1, board, word);
        board[i][j] = temp;
        return right || left || bottom || top;
    }
}
