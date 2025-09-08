import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Component } from '@angular/core';

@Component({
  selector: 'app-product',
  templateUrl: './product.component.html',
  styleUrls: ['./product.component.css']
})

@Injectable({
  providedIn: 'root'
})

export class ProductComponent {
  //API
  private apiUrl = 'http://localhost:5001/v1/Product';
  private categoryApiUrl = 'http://localhost:5001/v1/Category';

  //Constructor
  constructor(private http: HttpClient) { }

  //Get
  getAllProducts(): Observable<{ ListProductByCategoryIdObj: any[] }> {
    return this.http.get<{ ListProductByCategoryIdObj: any[] }>(this.apiUrl + "/GetAllProducts");
  }

  getCategoryById(categoryId: number): Observable<any> {
    const reqBody = { id: categoryId }; 
    return this.http.post<any>(
      this.categoryApiUrl + "/GetCategoryByCategoryId",
      reqBody
    );
  }

  getAllCategories(): Observable<{ ListCategoryByCategoryIdObj: any[] }> {
    return this.http.get<{ ListCategoryByCategoryIdObj: any[] }>(this.categoryApiUrl + "/GetAllCategories");
  }

  //Add
  addProduct(productCode: string, productName: string, price: number, categoryId: number): Observable<any> {
    const requestBody = {
      ProductCode: productCode,
      ProductName: productName,
      Price: price,
      CategoryId: categoryId,
    };
    return this.http.post(this.apiUrl + "/AddEditProduct", requestBody);
  }

  //Delete
  deleteProduct(productCode: string): Observable<any> {
    console.log(productCode);
    const productDelete = {
      Code: productCode
    };
    return this.http.post(this.apiUrl + "/DeleteProduct", productDelete);
  }

  //Edit
  editProduct(productCode: string, productName: string, price: number, categoryId: number | null): Observable<any> {
    const requestBody = {
      ProductCode: productCode,
      ProductName: productName,
      Price: price,
      CategoryId: categoryId,
    };
    return this.http.post(this.apiUrl + "/EditProduct", requestBody);
  }

}
