package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.model.Place
import at.binaryibk.schnitzel.service.PlaceService
import org.springframework.web.bind.annotation.*

@RestController
@RequestMapping("api/admin/place")
class PlaceController(val placeService: PlaceService) {
    @GetMapping
    fun load() = placeService.findAll()

    @PostMapping
    fun create(@RequestBody place: Place) = placeService.create(place)

    @DeleteMapping
    fun delete(@RequestParam id: Long) = placeService.delete(id)
}
