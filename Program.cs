global using System.Numerics;
global using Raylib_cs;


Raylib.InitWindow(1280, 720, "winter project");
Raylib.SetTargetFPS(60);

Texture2D richter = Raylib.LoadTexture("SprRichter.png");
Texture2D gun = Raylib.LoadTexture("gun.png");
Texture2D player = Raylib.LoadTexture("mainguy.png");

Rectangle charSource = new(0, 0, player.Width, player.Height);
Rectangle gunSource = new(0, 0, gun.Width, gun.Height);

Vector2 pos = new(640, 360);
Vector2 movement = new(1, 1);
Vector2 bulletMovement = new(1, 1);
Vector2 bulletPos = new(0, 0);
float speed = 5;

int points = 0;


List<Bullet> bullets = [];

Rectangle PlayerBox = new(100, 100, player.Width * 7, player.Height * 7);
Rectangle gunBox = new(100, 100, gun.Width, gun.Height);
Rectangle TargetBox = new(Random.Shared.Next(0, 1270), Random.Shared.Next(0, 710), 10, 10);



float angle = 0;
while (!Raylib.WindowShouldClose())
{
    movement = Vector2.Zero;
    bulletMovement = Vector2.Zero;

    Vector2 mPos = Raylib.GetMousePosition();

    gunBox.Position = PlayerBox.Position;

    if (Raylib.IsKeyDown(KeyboardKey.D)) movement.X = 1;
    if (Raylib.IsKeyDown(KeyboardKey.A)) movement.X = -1;
    if (Raylib.IsKeyDown(KeyboardKey.S)) movement.Y = 1;
    if (Raylib.IsKeyDown(KeyboardKey.W)) movement.Y = -1;
    if (Raylib.IsKeyDown(KeyboardKey.LeftShift)) speed = 7;
    if (Raylib.IsKeyReleased(KeyboardKey.LeftShift)) speed = 5;

    Vector2 mouseR = Vector2.Normalize(Raylib.GetMousePosition() - PlayerBox.Position);

    angle = MathF.Atan2(mouseR.Y, mouseR.X) * (180 / MathF.PI);
    // float radians = 

    if (Raylib.IsMouseButtonPressed(MouseButton.Left))
    {
        bullets.Add(new(PlayerBox.Position, mouseR));
    }

    if (mouseR.X < 0)
    {
        charSource.Width = -player.Width;
        gunSource.Height = -gun.Height;
    }
    else
    {
        charSource.Width = +player.Width;
        gunSource.Height = +gun.Height;

    }

    if (movement.Length() > 0)
    {
        movement = Vector2.Normalize(movement);
    }

    foreach (Bullet bullet in bullets)
    {
        bullet.position += bullet.movement;
    }

    bullets.RemoveAll(b =>
    {
        if (b.position.X < 0 || b.position.Y < 0) return true;
        else if (b.position.X > 1280 || b.position.Y > 720) return true;
        else return false;
    }
    );

    PlayerBox.Position += movement * speed;
    // bulletSize.Position += bulletMovement * speed;

    if (PlayerBox.X < 0) PlayerBox.X = 0;

    if (PlayerBox.X > 1325 - PlayerBox.Width)
        PlayerBox.X = 1325 - PlayerBox.Width;

    if (PlayerBox.Y < 0) PlayerBox.Y = 0;

    if (PlayerBox.Y > 750 - PlayerBox.Height)
        PlayerBox.Y = 750 - PlayerBox.Height;

    List<Bullet> bulletsToRemove = [];
    foreach (Bullet bullet in bullets)
    {
        if (Raylib.CheckCollisionCircleRec(bullet.position, 25, TargetBox))
        {
            bulletsToRemove.Add(bullet);
            TargetBox.X = Random.Shared.Next(1270);
            TargetBox.Y = Random.Shared.Next(710);
            points++;
        }
    }

    foreach (Bullet bullet in bulletsToRemove)
    {
        bullets.Remove(bullet);
    }

    bulletsToRemove.Clear();


    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.DarkBlue);

    //Raylib.DrawRectangleRec(PlayerBox, Color.G

    // Raylib.DrawTextureEx(character, PlayerBox.Position, angle, 1, Color.White);
    Raylib.DrawTexturePro(player, charSource, PlayerBox, PlayerBox.Size / 2, 0, Color.White);
    Raylib.DrawTexturePro(gun, gunSource, gunBox, gunBox.Size / 2, angle, Color.White);

    Raylib.DrawRectangleRec(TargetBox, Color.Black);

    foreach (Bullet bullet in bullets)
    {
        Raylib.DrawCircleV(bullet.position, 10, Color.Black);
    }


    Raylib.DrawText($"scrap : {points}", 10, 10, 32, Color.White);
    Raylib.EndDrawing();
}



