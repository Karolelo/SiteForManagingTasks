import {Component, inject, OnInit} from '@angular/core';
import {MatCard, MatCardActions, MatCardHeader, MatCardSubtitle, MatCardTitle} from '@angular/material/card';
import {MatButton} from '@angular/material/button';
import {UserService} from '../../../../core/services/user.service';
import {UserModel} from '../../../../core/models/user.model';
import {Router} from '@angular/router';

@Component({
  selector: 'app-user-list',
  imports: [
    MatCardHeader,
    MatCard,
    MatCardTitle,
    MatCardSubtitle,
    MatButton,
    MatCardActions
  ],
  templateUrl: './user-list.html',
  styleUrl: './user-list.css',
})
export class UserList implements OnInit{
  private userService = inject(UserService);
  private router = inject(Router);
  users: UserModel[] = [];


   ngOnInit(): void {
    this.userService.getAllUsers().subscribe({
     next: (users) => this.users = users,
     error: (err)=> console.log(err) //rozwiązanie tymczasowe potem zmienie to jakos
    })
   }

   goToUsersTasks(userId: number): void {
      this.router.navigate(['assignments',userId]).then();
   }

}
