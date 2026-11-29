using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<List<Item>> items = new List<List<Item>>();

    public Hand hand;
}

public class Hand
{
    private Finger[] fingers = new Finger[5];
    private List<Bracelet> bracelets = new List<Bracelet>();
    private Watch watch;
}

public class Finger
{
    public Ring ring;
}

public class Ring
{
    
}

public class Watch
{
    
}

public class Bracelet
{
    
}