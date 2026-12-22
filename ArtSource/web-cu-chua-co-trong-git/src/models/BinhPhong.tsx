// Tự sinh bởi scripts/import-models.mjs từ art/models/BinhPhong.glb. Đừng sửa tay: chạy lại npm run models.

import * as THREE from 'three'
import type { ComponentProps } from 'react'
import { useGLTF } from '@react-three/drei'
import type { GLTF } from 'three-stdlib'

type GLTFResult = GLTF & {
  nodes: {
    Be001: THREE.Mesh
    Canh0: THREE.Mesh
    DauSen1: THREE.Mesh
    MatKhung: THREE.Mesh
    MuNgoi: THREE.Mesh
    Nhuy: THREE.Mesh
    OTron: THREE.Mesh
  }
  materials: {
    Tx_DaNen: THREE.MeshStandardMaterial
    Mat_TrangNga: THREE.MeshStandardMaterial
    Mat_DoGach: THREE.MeshStandardMaterial
    Tx_Voi: THREE.MeshStandardMaterial
    Tx_Ngoi: THREE.MeshStandardMaterial
    Mat_ThepVang: THREE.MeshStandardMaterial
    Mat_XanhNgoc: THREE.MeshStandardMaterial
  }
  animations: THREE.AnimationClip[]
}

export function BinhPhong(props: ComponentProps<'group'>) {
  const { nodes, materials } = useGLTF('/models/BinhPhong.glb') as unknown as GLTFResult
  return (
    <group {...props} dispose={null}>
      <mesh name="Be001" castShadow receiveShadow geometry={nodes.Be001.geometry} material={materials.Tx_DaNen} position={[0, 0.17, 0]} userData={{ name: 'Be.001' }} />
      <mesh name="Canh0" castShadow receiveShadow geometry={nodes.Canh0.geometry} material={materials.Mat_TrangNga} position={[0.24, 1.2, 0.27]} rotation={[0, 0, -Math.PI / 2]} userData={{ name: 'Canh0' }} />
      <mesh name="DauSen1" castShadow receiveShadow geometry={nodes.DauSen1.geometry} material={materials.Mat_DoGach} position={[1.5, 2.5, 0]} userData={{ name: 'DauSen1' }} />
      <mesh name="MatKhung" castShadow receiveShadow geometry={nodes.MatKhung.geometry} material={materials.Tx_Voi} position={[0, 1.2, 0.2]} userData={{ name: 'MatKhung' }} />
      <mesh name="MuNgoi" castShadow receiveShadow geometry={nodes.MuNgoi.geometry} material={materials.Tx_Ngoi} rotation={[0, Math.PI / 2, 0]} userData={{ name: 'MuNgoi' }} />
      <mesh name="Nhuy" castShadow receiveShadow geometry={nodes.Nhuy.geometry} material={materials.Mat_ThepVang} position={[0, 1.2, 0.28]} userData={{ name: 'Nhuy' }} />
      <mesh name="OTron" castShadow receiveShadow geometry={nodes.OTron.geometry} material={materials.Mat_XanhNgoc} position={[0, 1.2, 0.23]} rotation={[Math.PI / 2, 0, 0]} userData={{ name: 'OTron' }} />
    </group>
  )
}

useGLTF.preload('/models/BinhPhong.glb')
