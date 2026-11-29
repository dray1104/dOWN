using UnityEngine;
using System.Collections.Generic;


public static class Level 
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static float Height = 500;
    public static float Width = 500;
    public static float Scale = 1.0f;
    public static float IconScale = 0.07f;
    public static float padding = 0.01f;
    public static float roomGenerationChance = 0.5f;

    public static int RoomLimit = 6;

    public static Sprite TreasureRoomIcon;
    public static Sprite BossRoomIcon;
    public static Sprite ShopRoomIcon;
    public static Sprite UnexploredRoomIcon;
    public static Sprite DefaultRoomIcon;
    public static Sprite CurrentRoomIcon;

    public static List<Room> Rooms = new List<Room>();
    public static Room CurrentRoom;

}
public class Room
{
    public int RoomNumber = 0;
    public Vector2 Location;
    public Sprite RoomImage;
}
