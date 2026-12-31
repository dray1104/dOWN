
using System.Diagnostics.Tracing;
using System.Numerics;
using UnityEngine;
using UnityEngine.UI;
using Vector2 = UnityEngine.Vector2;
public class GenerateLevel : MonoBehaviour
{
    public Sprite BRoom;
    public Sprite EmptyRoom;
    public Sprite ShopRoom;
    public Sprite TreasureRoom;
    public Sprite CurrentRoom;
    public Sprite UnexploredRoom;

    void DrawRoomOnMap(Room R)
    {
        GameObject MapTile = new GameObject("MapTile");
        Image RoomImage = MapTile.AddComponent<Image>();
        RoomImage.sprite = R.RoomImage;
        RectTransform rectTransform = MapTile.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(Level.Width * Level.IconScale, Level.Height * Level.IconScale);
        rectTransform.position  = R.Location * (Level.Scale * Level.IconScale * Level.Height + (Level.padding * Level.Height * Level.Scale));
        RoomImage.transform.SetParent(transform, false);

        Level.Rooms.Add(R);
    }

    bool CheckIfRoomExists(Vector2 v)
    {
       return(Level.Rooms.Exists(x => x.Location == v));
    }

    bool CheckIfRoomsAroundGeneratedRoom(Vector2 v, string direction)
    {
        switch (direction)
        {
            case "left":
                //check down, right, and up to see if any rooms exist, if they do, don't generate the room
                if(Level.Rooms.Exists(x => x.Location ==new Vector2(1, 0) + v) || Level.Rooms.Exists(x => x.Location == new Vector2(0, 1) + v) || Level.Rooms.Exists(x => x.Location == new Vector2(0, -1) + v))
                {
                    return true;
                }
                break;
            case "right":
            //check down, left, and up to see if any rooms exist, if they do, don't generate the room
                if(Level.Rooms.Exists(x => x.Location ==new Vector2(-1, 0) + v) || Level.Rooms.Exists(x => x.Location == new Vector2(0, 1) + v) || Level.Rooms.Exists(x => x.Location == new Vector2(0, -1) + v))
                {
                    return true;
                }
                break;
            case "up":
                //check down, right, and left to see if any rooms exist, if they do, don't generate the room
                if(Level.Rooms.Exists(x => x.Location ==new Vector2(0, -1) + v) || Level.Rooms.Exists(x => x.Location == new Vector2(1, 0) + v) || Level.Rooms.Exists(x => x.Location == new Vector2(-1, 0) + v))
                {
                    return true;
                }
                break;
            case "down":
                //check up, right, and left to see if any rooms exist, if they do, don't generate the room
                if(Level.Rooms.Exists(x => x.Location ==new Vector2(0, 1) + v) || Level.Rooms.Exists(x => x.Location == new Vector2(1, 0) + v) || Level.Rooms.Exists(x => x.Location == new Vector2(-1, 0) + v))
                {
                    return true;
                }
                break;
        }
        return false;
    }
int failsafe = 0;
    void Generate(Room room)
    {
        failsafe++;
        if (failsafe > 50)
        {
            Debug.Log("Failsafe triggered");
            return;
        }
      DrawRoomOnMap(room);
        //left
        if (Random.value > Level.roomGenerationChance)
        {
            Room newRoom = new Room();
            newRoom.Location = new Vector2(-1, 0) + room.Location;
            newRoom.RoomImage = Level.UnexploredRoomIcon;

            if (!CheckIfRoomExists(newRoom.Location))
            {
                if (!CheckIfRoomsAroundGeneratedRoom(newRoom.Location, "right"))
                {
                    if(Mathf.Abs(newRoom.Location.x) < Level.RoomLimit && Mathf.Abs(newRoom.Location.y) < Level.RoomLimit)
                    Generate(newRoom);
                }
            }
                
        }
        //right
        if (Random.value > Level.roomGenerationChance)
        {
            Room newRoom = new Room();
            newRoom.Location = new Vector2(1, 0) + room.Location;
            newRoom.RoomImage = Level.UnexploredRoomIcon;

            if(!CheckIfRoomExists(newRoom.Location))
            {
                if (!CheckIfRoomsAroundGeneratedRoom(newRoom.Location, "left"))
                {
                    if(Mathf.Abs(newRoom.Location.x) < Level.RoomLimit && Mathf.Abs(newRoom.Location.y) < Level.RoomLimit)
                    Generate(newRoom);
                }
            }
        }
        //up
        if (Random.value > Level.roomGenerationChance)
        {
            Room newRoom = new Room();
            newRoom.Location = new Vector2(0, 1) + room.Location;
            newRoom.RoomImage = Level.UnexploredRoomIcon;

            if (!CheckIfRoomExists(newRoom.Location))
            {
                if (!CheckIfRoomsAroundGeneratedRoom(newRoom.Location, "down"))
                {
                    if(Mathf.Abs(newRoom.Location.x) < Level.RoomLimit && Mathf.Abs(newRoom.Location.y) < Level.RoomLimit)
                    Generate(newRoom);
                }
            }
        }
        //down
        if (Random.value > Level.roomGenerationChance)
        {
            Room newRoom = new Room();
            newRoom.Location = new Vector2(0, -1) + room.Location;
            newRoom.RoomImage = Level.UnexploredRoomIcon;
            if (!CheckIfRoomExists(newRoom.Location))
            {
                if (!CheckIfRoomsAroundGeneratedRoom(newRoom.Location, "up"))
                {
                    if(Mathf.Abs(newRoom.Location.x) < Level.RoomLimit && Mathf.Abs(newRoom.Location.y) < Level.RoomLimit)
                    Generate(newRoom);
                }
            }
        }
       
    }

    private void GenerateBossRoom()
    {
        float MaxNumber = 0;
        Vector2 FarthestRoom = Vector2.zero;

        foreach(Room R in Level.Rooms)
        {
            if(Mathf.Abs(R.Location.x) >= MaxNumber)
            {
                MaxNumber = Mathf.Abs(R.Location.x);
                FarthestRoom = R.Location;
            }
            else if (Mathf.Abs(R.Location.y) >= MaxNumber)
            {
                MaxNumber = Mathf.Abs(R.Location.y);
                FarthestRoom = R.Location;
            }
        }
        Debug.Log(FarthestRoom);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Level.DefaultRoomIcon = EmptyRoom;
        Level.BossRoomIcon = BRoom;
        Level.ShopRoomIcon = ShopRoom;
        Level.TreasureRoomIcon = TreasureRoom;
        Level.CurrentRoomIcon = CurrentRoom;
        Level.UnexploredRoomIcon = UnexploredRoom;
    }
    void Start()
    {
        

        Room StartRoom = new Room();
        StartRoom.Location = Vector2.zero;
        StartRoom.RoomImage = Level.CurrentRoomIcon;

        DrawRoomOnMap(StartRoom);

        //left
        if (Random.value > Level.roomGenerationChance)
        {
            Room newRoom = new Room();
            newRoom.Location = new Vector2(-1, 0);
            newRoom.RoomImage = Level.UnexploredRoomIcon;
            if (!CheckIfRoomExists(newRoom.Location))
            {
                if (!CheckIfRoomsAroundGeneratedRoom(newRoom.Location, "right"))
                {
                    Generate(newRoom);
                }
            }
        }
        //right
        if (Random.value > Level.roomGenerationChance)
        {
            Room newRoom = new Room();
            newRoom.Location = new Vector2(1, 0);
            newRoom.RoomImage = Level.UnexploredRoomIcon;
            if (!CheckIfRoomExists(newRoom.Location))
            {
                if (!CheckIfRoomsAroundGeneratedRoom(newRoom.Location, "left"))
                {
                    Generate(newRoom);
                }
            }
        }
        //up
        if (Random.value > Level.roomGenerationChance)
        {
            Room newRoom = new Room();
            newRoom.Location = new Vector2(0, 1);
            newRoom.RoomImage = Level.UnexploredRoomIcon;
            if (!CheckIfRoomExists(newRoom.Location))
            {
                if (!CheckIfRoomsAroundGeneratedRoom(newRoom.Location, "down"))
                {
                    Generate(newRoom);
                }
            }
        }
        //down
        if (Random.value > Level.roomGenerationChance)
        {
            Room newRoom = new Room();
            newRoom.Location = new Vector2(0, -1);
            newRoom.RoomImage = Level.UnexploredRoomIcon;
            if (!CheckIfRoomExists(newRoom.Location))
            {
                if (!CheckIfRoomsAroundGeneratedRoom(newRoom.Location, "up"))
                {
                    Generate(newRoom);
                }
            }
        }
        GenerateBossRoom();

    }

    }

    // Update is called once per frame
   

