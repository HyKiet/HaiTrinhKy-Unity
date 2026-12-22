// NPC low-poly kiểu anime (engine3d/Person): đứng thở nhẹ và quay mặt về người chơi khi người chơi tới gần.
// NPC do nhóm code dựng (GDD 15); muốn đổi trang phục thì truyền `look`.
import { useFrame } from '@react-three/fiber'
import { useRef } from 'react'
import * as THREE from 'three'
import { HIP, Person, type PersonLook } from './Person'

interface Props {
  position: readonly number[]
  /** Màu áo (tắt nhanh cho `look.coat`) */
  coat?: string
  /** Trang phục đầy đủ; ghi đè `coat` */
  look?: Partial<PersonLook>
  /** Quay mặt theo người chơi khi đứng gần */
  lookAtPlayer?: boolean
  rotationY?: number
}

const tmp = new THREE.Vector3()

export function Npc({ position, coat = '#2e3f63', look, lookAtPlayer = true, rotationY = 0 }: Props) {
  const root = useRef<THREE.Group>(null)
  const body = useRef<THREE.Group>(null)
  useFrame(({ clock, camera }, dt) => {
    const t = clock.elapsedTime
    if (body.current) {
      body.current.scale.y = 1 + Math.sin(t * 1.6) * 0.012
      body.current.position.y = HIP + Math.sin(t * 1.6) * 0.004
    }
    const g = root.current
    if (!g || !lookAtPlayer) return
    tmp.set(camera.position.x - g.position.x, 0, camera.position.z - g.position.z)
    if (tmp.lengthSq() > 144) return
    const want = Math.atan2(tmp.x, tmp.z)
    const diff = Math.atan2(Math.sin(want - g.rotation.y), Math.cos(want - g.rotation.y))
    g.rotation.y += diff * Math.min(1, dt * 3)
  })
  return (
    <group ref={root} position={[position[0], position[1], position[2]]} rotation-y={rotationY}>
      <Person look={{ coat, ...look }} rig={{ body }} />
    </group>
  )
}
