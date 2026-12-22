// Tự sinh bởi scripts/import-models.mjs từ art/models/BiaDa.glb. Đừng sửa tay: chạy lại npm run models.

import * as THREE from 'three'
import type { ComponentProps } from 'react'
import { useGLTF } from '@react-three/drei'
import type { GLTF } from 'three-stdlib'

type GLTFResult = GLTF & {
  nodes: {
    Be: THREE.Mesh
    BeChi: THREE.Mesh
    Chu01: THREE.Mesh
    May1: THREE.Mesh
  }
  materials: {
    Tx_Da: THREE.MeshStandardMaterial
    Tx_DaNen: THREE.MeshStandardMaterial
    Mat_Den: THREE.MeshStandardMaterial
  }
  animations: THREE.AnimationClip[]
}

export function BiaDa(props: ComponentProps<'group'>) {
  const { nodes, materials } = useGLTF('/models/BiaDa.glb') as unknown as GLTFResult
  return (
    <group {...props} dispose={null}>
      <mesh name="Be" castShadow receiveShadow geometry={nodes.Be.geometry} material={materials.Tx_Da} position={[0, 0.18, 0]} userData={{ name: 'Be' }} />
      <mesh name="BeChi" castShadow receiveShadow geometry={nodes.BeChi.geometry} material={materials.Tx_DaNen} position={[0, 0.4, 0]} userData={{ name: 'BeChi' }} />
      <mesh name="Chu01" castShadow receiveShadow geometry={nodes.Chu01.geometry} material={materials.Mat_Den} position={[-0.25, 1.56, 0.11]} userData={{ name: 'Chu01' }} />
      <mesh name="May1" castShadow receiveShadow geometry={nodes.May1.geometry} material={materials.Tx_DaNen} userData={{ name: 'May1' }} />
    </group>
  )
}

useGLTF.preload('/models/BiaDa.glb')
