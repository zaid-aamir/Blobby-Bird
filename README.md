This project consists of game files made in Unity and has, including the game files, a git ignore and readme file.

This project is a copy of the popular flappy bird game, made by me over the course of 4 days. It was done with the help from chatgpt, to assist in errors. It was made as practice for my journey in programming.
To view this game, you can download the files and run them on unity. Below is a summary explanation of all the assets and codes in the project if you wish to change or fix something in it.

Files: 
  1. Physics Materials : Contains a 2d physics material created for the bouncy effect of the top border.
  2. Prefabs : Contains the pipe prefab for cloning.
  3. Scenes : Contains level scene.
  4. Scripts : Contains all scripts for the game.
  5. Text Mesh Pro : Contains the text data.

Scripts:
  1. BirdCode : Contains all code for the bird, including movement, death etc.
  2. PipeCode : Contains all code for the pipe after it has spawned, including size change and movement to the other side of the screen.
  3. PointManager : Contains code for managing points. Was made as a way to have a neutral object with the points.
  4. ScoreDisplay : Code to display score in the text. This could not be done in the PointManager script due to the class being static.
  5. spawnPipe : Code to spawn the pipes.

Final Notes: This game was only for practice, and I would appreciate any feedback. If you wish to change something in the game, I would appreciate if you could add better art or jumping mechanics.
