using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

namespace RubiksCube.script
{
    public class TestRotateCube : MonoBehaviour
    {
        private const int shuffleMovesNumberConst = 25;
        
        [Header("Settings")]
        public bool shuffleOnStart = true;
        public int shuffleMovesNumber = shuffleMovesNumberConst;
        public float rotationSpeed = 5f;
        public float animationDuration = 0.2f;

        [Header("Side Targets")]
        public GameObject front;
        public GameObject right;
        public GameObject left;
        public GameObject back;
        public GameObject up;
        public GameObject down;

        [Header("Cube")] public GameObject cubeRotator;
        public GameObject cubeModelGameObject;

        private List<Transform> cubes = new List<Transform>();
        private bool isAnimating = false;

        public enum RotationType
        {
            Front,
            Right,
            Up,
            Down,
            Left,
            Back
        }

        private void Awake()
        {
            foreach (Transform child in cubeModelGameObject.transform)
            {
                cubes.Add(child.transform);
            }
        }
        
        private void Start()
        {
            if (shuffleOnStart) ShuffleCube(shuffleMovesNumber);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.W))
                cubeRotator.transform.rotation = Quaternion.identity;

            if (Input.GetMouseButton(0))
            {
                float mouseX = Input.GetAxis("Mouse X");
                float mouseY = Input.GetAxis("Mouse Y");
                cubeRotator.transform.Rotate(Vector3.up, -mouseX * rotationSpeed, Space.World);
                cubeRotator.transform.Rotate(Vector3.right, mouseY * rotationSpeed, Space.World);
            }

            if (Input.GetKeyDown(KeyCode.F)) RotateAndReverseOnShift(RotationType.Front);
            if (Input.GetKeyDown(KeyCode.R)) RotateAndReverseOnShift(RotationType.Right);
            if (Input.GetKeyDown(KeyCode.L)) RotateAndReverseOnShift(RotationType.Left);
            if (Input.GetKeyDown(KeyCode.B)) RotateAndReverseOnShift(RotationType.Back);
            if (Input.GetKeyDown(KeyCode.U)) RotateAndReverseOnShift(RotationType.Up);
            if (Input.GetKeyDown(KeyCode.D)) RotateAndReverseOnShift(RotationType.Down);
        }

        public void RotateAndReverseOnShift(RotationType rotation)
        {
            Rotate(rotation, Input.GetKey(KeyCode.LeftShift));
        }

        public void Rotate(RotationType rotation, bool reverse = false, bool animate = true)
        {
            if (isAnimating) return;
            GameObject side = rotation switch
            {
                RotationType.Front => front,
                RotationType.Right => right,
                RotationType.Left => left,
                RotationType.Back => back,
                RotationType.Up => up,
                RotationType.Down => down,
                _ => null
            };
            if (side == null) return;
            foreach (Transform child in cubes.Where(child =>
                         Vector3.Project(child.transform.position - side.transform.position, side.transform.right)
                             .magnitude < 0.01f))
            {
                child.SetParent(side.transform);
            }
            
            if(animate)
                PlayRotateAnimation(side.transform, reverse);
            else
                side.transform.Rotate(Vector3.right, reverse ? -90f : 90f);
        }
        
        private void PlayRotateAnimation(Transform side, bool reverse)
        {
            if (isAnimating) return;
            isAnimating = true;
            float angle = reverse ? -90f : 90f;
            Quaternion startRotation = side.localRotation;
            Quaternion targetRotation = startRotation * Quaternion.AngleAxis(angle, Vector3.right);
            StartCoroutine(RotateOverTime(side, startRotation, targetRotation, animationDuration));
        }
        
        private System.Collections.IEnumerator RotateOverTime(Transform side, Quaternion startRotation, Quaternion targetRotation, float duration)
        {
            float elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / duration);
                side.localRotation = Quaternion.Slerp(startRotation, targetRotation, t) ;
                yield return null;
            }
            
            isAnimating = false;
            DetachAll();
            side.localRotation = targetRotation;
        }
        

        public void DetachAll()
        {
            foreach (Transform child in cubes)
            {
                child.SetParent(cubeModelGameObject.transform);
            }
        }

        public void ShuffleCube(int moves = shuffleMovesNumberConst)
        {
            for (int i = 0; i < moves; i++)
            {
                Rotate((RotationType)Random.Range(0, 6), Random.value > 0.5f, false);
            }
        }
    }
}
