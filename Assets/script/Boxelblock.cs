using UnityEngine;

public class Boxelblock : MonoBehaviour
{

    private int _blockType = 0;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetBlockType(int blockType)
    {
        _blockType = blockType;
    }
    public void SetBlockMaterial()
    {
        Material mat = GetComponent<Renderer>().material;
        switch (_blockType)
        {
            case 0:
                mat.color = Color.white;
                break;

            case 1:
                mat.color = Color.yellow;
                break;

            case 2:
                mat.color = Color.red;
                break;

            default:
                mat.color = Color.gray;
                break;
        }
        
    }
}
