// Tự sinh bởi scripts/import-models.mjs từ art/models/MieuHoangSa.glb. Đừng sửa tay: chạy lại npm run models.

import * as THREE from 'three'
import type { ComponentProps } from 'react'
import { useGLTF } from '@react-three/drei'
import type { GLTF } from 'three-stdlib'

type GLTFResult = GLTF & {
  nodes: {
    Bac1: THREE.Mesh
    BeLu: THREE.Mesh
    BoNoc: THREE.Mesh
    BoNocChi: THREE.Mesh
    CanhCua1: THREE.Mesh
    ['CauDoi+06']: THREE.Mesh
    ['CauDoiChu+060']: THREE.Mesh
    CoDiem: THREE.Mesh
  }
  materials: {
    Tx_DaNen: THREE.MeshStandardMaterial
    Tx_Da: THREE.MeshStandardMaterial
    Tx_Ngoi: THREE.MeshStandardMaterial
    PaletteMaterial001: THREE.MeshStandardMaterial
    Tx_Go: THREE.MeshStandardMaterial
    PaletteMaterial002: THREE.MeshStandardMaterial
    PaletteMaterial003: THREE.MeshStandardMaterial
    Tx_Voi: THREE.MeshStandardMaterial
  }
  animations: THREE.AnimationClip[]
}

export function MieuHoangSa(props: ComponentProps<'group'>) {
  const { nodes, materials } = useGLTF('/models/MieuHoangSa.glb') as unknown as GLTFResult
  return (
    <group {...props} dispose={null}>
      <mesh name="Bac1" castShadow receiveShadow geometry={nodes.Bac1.geometry} material={materials.Tx_DaNen} position={[0, 0.45, 3.05]} userData={{ name: 'Bac1' }} />
      <mesh name="BeLu" castShadow receiveShadow geometry={nodes.BeLu.geometry} material={materials.Tx_Da} position={[0, 0.3, 4.6]} userData={{ name: 'BeLu' }} />
      <mesh name="BoNoc" castShadow receiveShadow geometry={nodes.BoNoc.geometry} material={materials.Tx_Ngoi} position={[0, 5.51, 0]} userData={{ name: 'BoNoc' }} />
      <mesh name="BoNocChi" castShadow receiveShadow geometry={nodes.BoNocChi.geometry} material={materials.PaletteMaterial001} position={[0, 5.66, 0]} userData={{ name: 'BoNocChi' }} />
      <mesh name="CanhCua1" castShadow receiveShadow geometry={nodes.CanhCua1.geometry} material={materials.Tx_Go} position={[0.42, 1.66, 1.6]} rotation={[0, 0.55, 0]} userData={{ name: 'CanhCua1' }} />
      <mesh name="CauDoi+06" castShadow receiveShadow geometry={nodes['CauDoi+06'].geometry} material={materials.PaletteMaterial002} position={[0.62, 2.01, 2.59]} userData={{ name: 'CauDoi+0.6' }} />
      <mesh name="CauDoiChu+060" castShadow receiveShadow geometry={nodes['CauDoiChu+060'].geometry} material={materials.PaletteMaterial003} position={[0.62, 1.36, 2.62]} userData={{ name: 'CauDoiChu+0.60' }} />
      <mesh name="CoDiem" castShadow receiveShadow geometry={nodes.CoDiem.geometry} material={materials.Tx_Voi} position={[0, 4.31, -0.6]} userData={{ name: 'CoDiem' }} />
    </group>
  )
}

useGLTF.preload('/models/MieuHoangSa.glb')
