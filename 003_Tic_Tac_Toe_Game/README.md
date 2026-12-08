# Tic Tac Toe Game

## Overview

A simple **Tic Tac Toe** game developed using **C# and Windows Forms**, allowing two players to play against each other on a 3×3 board.

Players take turns placing their marks (X and O). The application checks the winning combinations after each move, identifies the winner, and updates the players' scores.

## Features

- Two-player gameplay (Player 1 and Player 2).
- Alternating turns between players.
- Detecting all possible winning combinations.
- Highlighting the three winning cells.
- Displaying the winner at the end of the round.
- Tracking and displaying each player's score.
- Detecting a draw when all cells are filled without a winner.
- Restarting the game while keeping the scores.
- Closing the game with a confirmation message.

## Technologies Used

- C#
- .NET Framework
- Windows Forms
- Visual Studio

## Concepts Applied

- Classes and Methods.
- Conditional Statements.
- Event Handling.
- Using PictureBox Controls.
- Working with Control Properties such as `Tag`, `Image`, and `BackColor`.
- Managing Game State.
- Using Counters and Variables.
- Displaying Messages with `MessageBox`.
- Working with Images and Resources.

## Project Structure

- `Program.cs` – Application entry point.
- `frmTicTacToeGame.cs` – Main game logic.
- `frmTicTacToeGame.Designer.cs` – Form controls and layout.
- `frmTicTacToeGame.resx` – Form resources and embedded resources.
- `003_Tic_Tac_Toe_Game.csproj` – Project configuration.

## Learning Context

This project is part of my practical work following **C# - Level 1** from the Programming Advices learning roadmap.

It provided an opportunity to practice event-driven programming, managing game states, handling user interactions, and implementing game logic through a Windows Forms application.
