// Tự sinh bởi scripts/import-models.mjs từ art/models/ThuyenThung.glb. Đừng sửa tay: chạy lại npm run models.

import * as THREE from 'three'
import type { ComponentProps } from 'react'
import { useGLTF } from '@react-three/drei'
import type { GLTF } from 'three-stdlib'

type GLTFResult = GLTF & {
  nodes: {
    Long: THREE.Mesh
    LuoiCheo: THREE.Mesh
    Vanh: THREE.Mesh
  }
  materials: {
    Tx_Cot: THREE.MeshStandardMaterial
    Tx_Go: THREE.MeshStandardMaterial
    Mat_Tre: THREE.MeshStandardMaterial
  }
  animations: THREE.AnimationClip[]
}

export function ThuyenThung(props: ComponentProps<'group'>) {
  const { nodes, materials } = useGLTF('/models/ThuyenThung.glb') as unknown as GLTFResult
  return (
    <group {...props} dispose={null}>
      <mesh name="Long" castShadow receiveShadow geometry={nodes.Long.geometry} material={materials.Tx_Cot} userData={{ name: 'Long' }} />
      <mesh name="LuoiCheo" castShadow receiveShadow geometry={nodes.LuoiCheo.geometry} material={materials.Tx_Go} position={[0.95, 0.15, -0.42]} rotation={[0, 0.6, -0.35]} userData={{ name: 'LuoiCheo' }} />
      <mesh name="Vanh" castShadow receiveShadow geometry={nodes.Vanh.geometry} material={materials.Mat_Tre} position={[0, 0.44, 0]} userData={{ name: 'Vanh' }} />
    </group>
  )
}

useGLTF.preload('/models/ThuyenThung.glb')
