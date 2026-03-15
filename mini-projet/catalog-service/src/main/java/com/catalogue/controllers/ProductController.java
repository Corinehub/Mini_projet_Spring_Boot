package com.catalogue.controllers;

import com.catalogue.models.Product;
import com.catalogue.repositories.ProductRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.Map;
import java.util.Optional;

@RestController
@RequestMapping("/api/products")
public class ProductController {

    @Autowired
    private ProductRepository repository;

    // GET /api/products — Lister tous les produits
    @GetMapping
    public ResponseEntity<List<Product>> getAll() {
        List<Product> products = repository.findAll();
        return ResponseEntity.ok(products);
    }

    // GET /api/products/{id} — Obtenir un produit par ID
    @GetMapping("/{id}")
    public ResponseEntity<?> getById(@PathVariable Long id) {
        Optional<Product> product = repository.findById(id);
        if (product.isEmpty()) {
            return ResponseEntity.status(HttpStatus.NOT_FOUND)
                    .body("Produit introuvable avec l'id : " + id);
        }
        return ResponseEntity.ok(product.get());
    }

    // POST /api/products — Ajouter un produit
    @PostMapping
    public ResponseEntity<Product> create(@RequestBody Product product) {
        Product saved = repository.save(product);
        return ResponseEntity.status(HttpStatus.CREATED).body(saved);
    }

    // PUT /api/products/{id}/stock — Mettre à jour le stock
    @PutMapping("/{id}/stock")
    public ResponseEntity<?> updateStock(@PathVariable Long id,
                                          @RequestBody Map<String, Integer> body) {
        Optional<Product> optional = repository.findById(id);
        if (optional.isEmpty()) {
            return ResponseEntity.status(HttpStatus.NOT_FOUND)
                    .body("Produit introuvable avec l'id : " + id);
        }
        Product product = optional.get();
        product.setStock(body.get("stock"));
        repository.save(product);
        return ResponseEntity.ok(product);
    }

    // DELETE /api/products/{id} — Supprimer un produit
    @DeleteMapping("/{id}")
    public ResponseEntity<?> delete(@PathVariable Long id) {
        if (!repository.existsById(id)) {
            return ResponseEntity.status(HttpStatus.NOT_FOUND)
                    .body("Produit introuvable avec l'id : " + id);
        }
        repository.deleteById(id);
        return ResponseEntity.noContent().build();
    }
}
