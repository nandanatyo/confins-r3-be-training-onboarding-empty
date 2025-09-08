import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Component } from '@angular/core';

@Component({
  selector: 'app-category',
  templateUrl: './category.component.html',
  styleUrls: ['./category.component.css']
})

@Injectable({
  providedIn: 'root'
})

export class Category {

  private apiUrl = 'http://localhost:5001/v1/category/AddCategory';

  constructor(private http: HttpClient) { }

  //Buat nge add kategori
  addCategory(categoryName: string, isParent: boolean, parentId: number | null): Observable<any> {
    const requestBody = {
      CategoryName: categoryName,
      IsParent: isParent,
      ParentId: parentId
    };

    return this.http.post(this.apiUrl, requestBody);

  }

}
