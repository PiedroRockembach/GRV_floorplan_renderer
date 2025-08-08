using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using static FloorplanObject;
using Newtonsoft.Json;
using System.IO;

public class FloorplanBuilder : MonoBehaviour
{
    
    [SerializeField]
    private FloorplanObject _staticData;
    [SerializeField]
    // Espessura padrão de parede (profundidade no eixo perpendicular). Ajuste aqui ou exponha em FloorplanObject.
    private const float DEFAULT_WALL_THICKNESS = 0.1f;
    [SerializeField]
    private ModelList modelList;

    private GameObject _currentRoom;

    public GameObject CurrentRoom { get{ return _currentRoom; } set { } }
    private void OnEnable()
    {
        FloorplanManager.OnExecutionStart += CreateRoom;
        FloorplanManager.OnExecutionEnd += DestroyRoom;
        FloorplanManager.OnExecutionReload += ReloadRoom;
    }

    private void OnDisable()
    {
        FloorplanManager.OnExecutionStart -= CreateRoom;
        FloorplanManager.OnExecutionEnd -= DestroyRoom;
        FloorplanManager.OnExecutionReload -= ReloadRoom;
    }

    public void CreateRoom()
    {
        
        string path = Path.Combine(Application.persistentDataPath, "room_data_file.json");
        Debug.Log(path);
        
        if (!File.Exists(path))
        {
            Debug.LogError("JSON não encontrado em StreamingAssets!");
            return;
        }
        string json = File.ReadAllText(path);
        RoomFromJson newdata = JsonConvert.DeserializeObject<RoomFromJson>(json);
        Room room = new();
        room.name = "Novo Quarto";
        FloorArea floor = new();
        floor.x = 0;
        floor.y = 0;
        floor.w = newdata.width;
        floor.h = newdata.height;

        FloorplanManager.OnUpdateRoomScale?.Invoke(newdata.width, newdata.height);
        room.floor.Add(floor);

        foreach (var obj in newdata.objects)
        {
            

            if (obj.name == "door")
            {
                Door door = new();
                door.name = obj.name;
                door.x = obj.r == 180 | obj.r == 0 ? obj.x - (obj.w / 2) : obj.x;
                door.y = obj.r == 180 | obj.r == 0 ? obj.y : obj.y - (obj.w / 2);
                door.r = obj.r;
                door.width = obj.w;
                door.height = obj.z;
                Debug.Log("door y = " + door.y);
                door.offset = DEFAULT_WALL_THICKNESS / 2;
                door.prefab = modelList.Get("SingleDoor");
                room.doors.Add(door);
               

            }
            else
            {
                Furniture furn = new();
                furn.name = obj.name;
                furn.x = obj.x;
                furn.y = obj.y;
                furn.r = obj.r;
                furn.w = obj.w;
                furn.h = obj.h;
                furn.z = obj.z;
                furn.offset = obj.offset + (DEFAULT_WALL_THICKNESS / 2);
                Debug.Log("largura cama: " + furn.w);
                room.furniture.Add(furn);
            }

        }


        FloorplanObject fromJson = new FloorplanObject();
        fromJson.defaultWallMaterial = _staticData.defaultWallMaterial;
        fromJson.defaultFloorMaterial = _staticData.defaultFloorMaterial;
        fromJson.rooms.Add(room);
        fromJson.modelList = modelList;
        fromJson.wallHeight = 2.7f;
        BuildRooms(fromJson);
    }

    private void DestroyRoom() { 
        if(_currentRoom)
        {
            Destroy(_currentRoom);
            _currentRoom = null;
        }
    }

    public void ReloadRoom()
    {
        DestroyRoom();
        CreateRoom();
    }
    private void BuildRooms(FloorplanObject data)
    {
        foreach (var room in data.rooms)
        {
            if (room == null) continue;

            // Cria um GameObject contêiner para o cômodo
            GameObject comodoGO = new GameObject(string.IsNullOrEmpty(room.name) ? "Room" : room.name);

            // 1) Gerar segmentos de parede a partir das áreas de piso, removendo sobreposições parciais
            List<WallSegment> walls = new List<WallSegment>();
            if (room.floor != null)
            {
                foreach (var floor in room.floor)
                {
                    if (floor == null) continue;
                    // Cria o chão (plano) como um cubo fino
                    GameObject floorGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    floorGO.transform.parent = comodoGO.transform;
                    floorGO.transform.position = new Vector3(
                        floor.x + floor.w / 2f,
                        0f,
                        floor.y + floor.h / 2f
                    );
                    floorGO.transform.localScale = new Vector3(floor.w, 0.1f, floor.h);
                    floorGO.name = "Chao";

                    // Aplica material de piso
                    var floorRenderer = floorGO.GetComponent<MeshRenderer>();
                    if (room.floorMaterial != null)
                        floorRenderer.material = room.floorMaterial;
                    else if (data.defaultFloorMaterial != null)
                        floorRenderer.material = data.defaultFloorMaterial;

                    // Definir segmentos de arestas no plano XZ
                    // Parede “topo”: horizontal em Z = floor.y, X de floor.x até floor.x + floor.w
                    var segTopo = new WallSegment(isHorizontal: true, coord: floor.y, start: floor.x, end: floor.x + floor.w);
                    // Parede “base”: horizontal em Z = floor.y + floor.h
                    var segBase = new WallSegment(isHorizontal: true, coord: floor.y + floor.h, start: floor.x, end: floor.x + floor.w);
                    // Parede “esquerda”: vertical em X = floor.x, Z de floor.y até floor.y + floor.h
                    var segEsq = new WallSegment(isHorizontal: false, coord: floor.x, start: floor.y, end: floor.y + floor.h);
                    // Parede “direita”: vertical em X = floor.x + floor.w
                    var segDir = new WallSegment(isHorizontal: false, coord: floor.x + floor.w, start: floor.y, end: floor.y + floor.h);

                    AddWallSegment(walls, segTopo);
                    AddWallSegment(walls, segBase);
                    AddWallSegment(walls, segEsq);
                    AddWallSegment(walls, segDir);
                }
            }

            // 2) Processar portas: subtrair intervalos de parede ocupados por portas e instanciar portas + trechos de parede acima do vão
            if (room.doors != null && room.doors.Count > 0)
            {
                ProcessDoors(room, walls, comodoGO, data);
            }

            // 3) Instanciar os segmentos remanescentes de parede com altura completa
            float wallThickness = DEFAULT_WALL_THICKNESS;
            // Se quiser expor em FloorplanObject, troque para data.wallThickness (adicionar o campo).
            foreach (var seg in walls)
            {
                CreateWallGameObject(comodoGO, seg, room, data, yOffset: 0f, height: data.wallHeight, thickness: wallThickness);
            }

            // 4) Criar móveis, se houver
            if (room.furniture != null && room.furniture.Count > 0)
            {
                foreach (var furn in room.furniture)
                {
                    if (furn == null) continue;

                    GameObject furnGO;
                    // Tenta instanciar prefab via modelList, se existir
                    if (!string.IsNullOrEmpty(furn.name) && data.modelList != null)
                    {
                        var prefab = data.modelList.Get(furn.name);
                        if (prefab != null)
                        {
                            furnGO = Instantiate(prefab);
                        }
                        else
                        {
                            furnGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        }
                    }
                    else
                    {
                        furnGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    }

                    furnGO.name = string.IsNullOrEmpty(furn.name) ? "Furniture" : furn.name;
                    furnGO.transform.parent = comodoGO.transform;

                    float posX = furn.x;
                    float posZ = furn.y;
                    float posY = furn.offset;

                    furnGO.transform.localPosition = new Vector3(posX, posY, posZ);

                    Rescale3DObject rs = furnGO.GetComponent<Rescale3DObject>();
                    if(rs == null)
                    {
                        furnGO.transform.localScale = new Vector3(furn.h, furn.z, furn.w);
                    }else
                    {

                        rs.FitSize(new Vector3(furn.w, furn.z,furn.h), furn.r);
                    }
  
            


                }
            }
            this._currentRoom = comodoGO;
        }
    }

    /// <summary>
    /// Processa portas em room.doors:
    /// - Subtrai intervalos de parede ocupados pela porta dos segmentos existentes em 'walls'.
    /// - Instancia o prefab de porta no vão.
    /// - Se door.height < data.wallHeight, instancia trecho de parede acima do vão.
    /// Essa versão reconstrói a lista de segmentos para evitar mutação durante iteração
    /// e usa tolerância para comparação de coordenadas.
    /// </summary>
    private void ProcessDoors(
        FloorplanObject.Room room,
        List<WallSegment> walls,
        GameObject comodoGO,
        FloorplanObject data)
    {
        if (room.doors == null || room.doors.Count == 0) return;

        float wallHeight = data.wallHeight;
        // Espessura de porta/parede; use constante ou campo em FloorplanObject se existir
        float defaultThickness = DEFAULT_WALL_THICKNESS;

        const float coordTolerance = 1e-4f; // ajuste se necessário

        // Iterar cada porta, atualizando a lista de segmentos a cada iteração
        foreach (var door in room.doors)
        {
            if (door == null) continue;

            bool horiz = door.r ==0;
            float coord, doorStart, doorEnd;
            if (horiz)
            {
                coord = door.y;
                doorStart = door.x;
                doorEnd = door.x + door.width;
            }
            else
            {
                coord = door.x;
                doorStart = door.y;
                doorEnd = door.y + door.width;
            }

            
            // Validação básica
            if (doorEnd <= doorStart)
            {
                Debug.LogWarning($"Porta '{door.name}': intervalo inválido doorStart={doorStart}, doorEnd={doorEnd}. Pulando.");
                continue;
            }
            if (door.height > wallHeight)
            {
                Debug.LogWarning($"Porta '{door.name}': height maior que wallHeight. Limitando.");
                door.height = wallHeight;
            }

            // Lista temporária para reconstruir segmentos após esta porta
            List<WallSegment> updatedWalls = new List<WallSegment>();

            // Opcional: log inicial
            // Debug.Log($"Processando porta '{door.name}', horiz={horiz}, coord={coord}, intervalo=[{doorStart}, {doorEnd}]");

            foreach (var seg in walls)
            {
                // Se não for colinear (orientação diferente ou coord fixa fora da tolerância), mantém
                if (seg.IsHorizontal != horiz || Mathf.Abs(seg.Coord - coord) > coordTolerance)
                {
                    updatedWalls.Add(seg);
                    continue;
                }

                // Agora sabemos que orientação bate e coord quase igual → verificar overlap
                float overlapStart = Mathf.Max(seg.Start, doorStart);
                float overlapEnd = Mathf.Min(seg.End, doorEnd);
                if (overlapEnd <= overlapStart)
                {
                    // Sem overlap: mantém inteiro
                    updatedWalls.Add(seg);
                }
                else
                {
                    // Há sobreposição → recortar seg em até duas partes
                    // Parte antes do vão: [seg.Start, doorStart)
                    if (seg.Start < doorStart)
                    {
                        updatedWalls.Add(new WallSegment(horiz, coord, seg.Start, doorStart));
                    }
                    // Parte depois do vão: (doorEnd, seg.End]
                    if (doorEnd < seg.End)
                    {
                        updatedWalls.Add(new WallSegment(horiz, coord, doorEnd, seg.End));
                    }

                    // Instanciar porta no vão (apenas uma vez por porta)
                    InstantiateDoor(door, comodoGO, data, defaultThickness);
                
                    // Se porta não ocupa toda a altura, instanciar trecho superior de parede
                    if (door.height < wallHeight)
                    {
                        float upperHeight = wallHeight - door.offset - door.height ;
                        // Cria segmento igual ao vão no plano, mas só para a parte superior
                        var upperSeg = new WallSegment(horiz, coord, doorStart, doorEnd);
                        CreateWallGameObject(
                            comodoGO,
                            upperSeg,
                            room,
                            data,
                            yOffset: door.height + door.offset,
                            height: upperHeight,
                            thickness: defaultThickness
                        );
                    }
                    if(door.offset > 0)
                    {
                        
                        var lowerSegment = new WallSegment(horiz, coord, doorStart, doorEnd);
                        CreateWallGameObject(
                            comodoGO,
                            lowerSegment,
                            room,
                            data,
                            yOffset:0f,
                            height: door.offset,
                            thickness: defaultThickness
                        );
                    }
                }
            }

        
            walls.Clear();
            walls.AddRange(updatedWalls);
        }
    }


    /// <summary>
    /// Instancia o prefab de porta em comodoGO, posicionado e rotacionado corretamente, e ajusta escala para width, height e espessura.
    /// </summary>
    private void InstantiateDoor(Door door, GameObject comodoGO, FloorplanObject data, float doorThickness)
    {
        if (door.prefab == null)
        {
            Debug.LogWarning($"Room '{comodoGO.name}': porta '{door.name}' não tem prefab atribuído.");
            return;
        }

        Vector3 pos;
        Quaternion rot;
        if (door.r == 0)
        {
            pos = new Vector3(door.x + door.width/2, door.offset, door.y);
        } else
        {
            pos = new Vector3(door.x, door.offset, door.y + door.width /2);
        }
        

        GameObject doorGO = Instantiate(door.prefab);
        doorGO.name = string.IsNullOrEmpty(door.name) ? "Door" : door.name;
        doorGO.transform.localPosition = pos;
        

        float scaleX = door.width; 
        float scaleY = door.height;
        float scaleZ = DEFAULT_WALL_THICKNESS / 2;
        
        doorGO.GetComponent<Rescale3DObject>().FitSize(new Vector3(scaleX, scaleY, scaleZ), door.r);
        doorGO.transform.parent = comodoGO.transform;
    }

    /// <summary>
    /// Adiciona um segmento de parede, removendo sobreposições parciais com segmentos existentes.
    /// </summary>
    private void AddWallSegment(List<WallSegment> walls, WallSegment newSeg)
    {
        List<WallSegment> remaining = new List<WallSegment> { newSeg };
        var existingCopy = walls.ToList();
        foreach (var existing in existingCopy)
        {
            for (int i = remaining.Count - 1; i >= 0; i--)
            {
                var part = remaining[i];
                if (existing.IsColinear(part) && existing.HasOverlap(part))
                {
                    var (ovStart, ovEnd) = existing.GetOverlapInterval(part);
                    // Remover existing e re-adicionar fatias não sobrepostas
                    walls.Remove(existing);
                    if (existing.Start < ovStart)
                        walls.Add(new WallSegment(existing.IsHorizontal, existing.Coord, existing.Start, ovStart));
                    if (ovEnd < existing.End)
                        walls.Add(new WallSegment(existing.IsHorizontal, existing.Coord, ovEnd, existing.End));
                    // Ajustar parte do novo segmento
                    remaining.RemoveAt(i);
                    if (part.Start < ovStart)
                        remaining.Add(new WallSegment(part.IsHorizontal, part.Coord, part.Start, ovStart));
                    if (ovEnd < part.End)
                        remaining.Add(new WallSegment(part.IsHorizontal, part.Coord, ovEnd, part.End));
                }
            }
        }
        // Adicionar restantes
        foreach (var part in remaining)
            walls.Add(part);
    }

    /// <summary>
    /// Cria um cubo de parede para o segmento, com altura e yOffset opcionais, e espessura dada.
    /// </summary>
    private void CreateWallGameObject(
        GameObject parent,
        WallSegment seg,
        FloorplanObject.Room room,
        FloorplanObject data,
        float yOffset,
        float height,
        float thickness)
    {
        float length = seg.End - seg.Start;
        Vector3 pos;
        Vector3 scale;
        if (seg.IsHorizontal)
        {
            float xCenter = seg.Start + length / 2f;
            float zCoord = seg.Coord;
            pos = new Vector3(xCenter, yOffset + height / 2f, zCoord);
            scale = new Vector3(length, height, thickness);
        }
        else
        {
            float xCoord = seg.Coord;
            float zCenter = seg.Start + length / 2f;
            pos = new Vector3(xCoord, yOffset + height / 2f, zCenter);
            scale = new Vector3(thickness, height, length);
        }

        GameObject wallGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wallGO.transform.parent = parent.transform;
        wallGO.transform.localPosition = pos;
        wallGO.transform.localScale = scale;
        wallGO.name = "Parede";

        var renderer = wallGO.GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            if (room.wallMaterial != null)
                renderer.material = room.wallMaterial;
            else if (data.defaultWallMaterial != null)
                renderer.material = data.defaultWallMaterial;
        }
    }

    /// <summary>
    /// Representa um segmento de parede no plano XZ: orientação, coord fixa e intervalo Start-End.
    /// </summary>
    public class WallSegment
    {
        public bool IsHorizontal;
        public float Coord;  // se horizontal: Z fixa; se vertical: X fixa
        public float Start;  // menor valor em X (se horizontal) ou Z (se vertical)
        public float End;    // maior valor

        public WallSegment(bool isHorizontal, float coord, float start, float end)
        {
            IsHorizontal = isHorizontal;
            Coord = coord;
            Start = Mathf.Min(start, end);
            End = Mathf.Max(start, end);
        }

        public bool IsColinear(WallSegment other)
        {
            return this.IsHorizontal == other.IsHorizontal
                   && Mathf.Approximately(this.Coord, other.Coord);
        }

        public bool HasOverlap(WallSegment other)
        {
            if (!IsColinear(other)) return false;
            float overlapStart = Mathf.Max(this.Start, other.Start);
            float overlapEnd = Mathf.Min(this.End, other.End);
            return overlapEnd > overlapStart;
        }

        public (float overlapStart, float overlapEnd) GetOverlapInterval(WallSegment other)
        {
            float overlapStart = Mathf.Max(this.Start, other.Start);
            float overlapEnd = Mathf.Min(this.End, other.End);
            return (overlapStart, overlapEnd);
        }
    }
}

