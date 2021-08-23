package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.model.Place
import at.binaryibk.schnitzel.service.PlaceService
import org.springframework.web.bind.annotation.*

@RestController
@RequestMapping("api/admin/place")
class PlaceController(val placeService: PlaceService) {
    @GetMapping
    fun load(@RequestParam(required = false) subjectId: Long? = null) =
        if (subjectId != null) placeService.findBySubject(subjectId) else placeService.findAll()

    @PostMapping
    fun create(@RequestBody place: Place) = placeService.create(place)

    @DeleteMapping
    fun delete(@RequestParam id: String) = placeService.delete(id)
}
