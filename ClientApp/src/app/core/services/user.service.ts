import {inject, Injectable} from '@angular/core';
import {HttpClient} from '@angular/common/http';
import {Observable} from 'rxjs';
import {UserModel} from '../models/user.model';
import {environment} from '../../../environments/environmnet';

@Injectable({
  providedIn: 'root',
})
export class UserService {
  private http = inject(HttpClient)
  private readonly apiUrl = `${environment.apiUrl}/api/User`;
  getAllUsers():Observable<UserModel[]>{
    return this.http.get<UserModel[]>(this.apiUrl);
  }
}
