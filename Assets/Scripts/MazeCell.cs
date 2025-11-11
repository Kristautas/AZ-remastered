using UnityEngine;

public class MazeCell : MonoBehaviour
{
    [SerializeField] private GameObject _leftWall;
    [SerializeField] private GameObject _rightWall;
    [SerializeField] private GameObject _topWall;
    [SerializeField] private GameObject _bottomWall;
    [SerializeField] private GameObject _unvisitedBlock;
    
    public bool hasLeftWall = true;
    public bool hasRightWall = true;
    public bool hasTopWall = true;
    public bool hasBottomWall = true;
    
    public bool isVisited { get; private set; }

    public void Visit()
    {
        isVisited = true;
        _unvisitedBlock.SetActive(false);
    }

    public void clearLeftWall()
    {
        _leftWall.SetActive(false);
    }
    public void clearRightWall()
    {
        _rightWall.SetActive(false);
    }
    public void clearTopWall()
    {
        _topWall.SetActive(false);
    }
    public void clearBottomWall()
    {
        _bottomWall.SetActive(false);
    }

}
