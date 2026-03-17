import {inject, Injectable} from '@angular/core';
import {HttpClient} from '@angular/common/http';
import {Observable} from 'rxjs';
import {UserModel} from '../models/user.model';

@Injectable({
  providedIn: 'root',
})
export class UserService {
  private http = inject(HttpClient)

  getAllUsers():Observable<UserModel[]>{
    return this.http.get<UserModel[]>("api/User");
  }
}
