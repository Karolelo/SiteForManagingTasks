import {UserType} from './enums';

export interface UserModel {
  id: number,
  name: string,
  type: UserType,
  taskIds: number[]
}
