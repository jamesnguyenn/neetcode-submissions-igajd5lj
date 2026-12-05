public class Solution {
    public bool Exist(char[][] board, string word) {
        if(board.Length < 1  || string.IsNullOrEmpty(word)) return false;
        for(var i = 0; i < board.Length; i++)
        {
            for(var j = 0; j < board[0].Length; j++)
            {
                if(DFS(board, word, 0, i, j)) return true;
            }
        }
        return false;
    }
    private bool DFS(char[][] board, string word, int indexWord, int i, int j)
    {
        if(indexWord == word.Length) return true;
        if( i < 0 || j < 0 || i >= board.Length || j >= board[0].Length || board[i][j] == '#' || board[i][j] != word[indexWord]) return false;

        var temp = board[i][j];
        board[i][j] = '#';

        indexWord++;

        var left = this.DFS(board, word, indexWord, i - 1, j);
        var right = this.DFS(board, word, indexWord, i + 1, j);
        var top = this.DFS(board, word, indexWord, i, j - 1);
        var bottom = this.DFS(board, word, indexWord, i, j + 1);

        board[i][j] =temp;
        return left || right || top ||bottom;
    }
}
