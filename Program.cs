using System;

class Program
{
    static void Main()
    {
        const int N = 8;
        char[,] board = new char[N, N];
        int turtleX = 7, turtleY = 0; // T always starts bottom-left
        int dir = 1; // 0=up, 1=right, 2=down, 3=left

        // Directions: up, right, down, left
        int[] dx = { -1, 0, 1, 0 };
        int[] dy = { 0, 1, 0, -1 };

        // Read board
        for (int i = 0; i < N; i++)
        {
            string line = Console.ReadLine();
            for (int j = 0; j < N; j++)
                board[i, j] = line[j];
        }

        string program = Console.ReadLine();

        bool bug = false;

        foreach (char cmd in program)
        {
            if (bug) break;

            if (cmd == 'F')
            {
                int nx = turtleX + dx[dir];
                int ny = turtleY + dy[dir];

                // Check bounds
                if (nx < 0 || nx >= N || ny < 0 || ny >= N)
                {
                    bug = true;
                    break;
                }

                char target = board[nx, ny];
                if (target == '.' || target == 'D')
                {
                    turtleX = nx;
                    turtleY = ny;
                }
                else
                {
                    bug = true;
                    break;
                }
            }
            else if (cmd == 'R')
            {
                dir = (dir + 1) % 4;
            }
            else if (cmd == 'L')
            {
                dir = (dir + 3) % 4; // turn left
            }
            else if (cmd == 'X')
            {
                int nx = turtleX + dx[dir];
                int ny = turtleY + dy[dir];

                // Check bounds
                if (nx < 0 || nx >= N || ny < 0 || ny >= N)
                {
                    bug = true;
                    break;
                }

                if (board[nx, ny] == 'I')
                {
                    board[nx, ny] = '.'; // melt ice
                }
                else
                {
                    bug = true;
                    break;
                }
            }
        }

        if (!bug && board[turtleX, turtleY] == 'D')
            Console.WriteLine("Diamond!");
        else
            Console.WriteLine("Bug!");
    }
}