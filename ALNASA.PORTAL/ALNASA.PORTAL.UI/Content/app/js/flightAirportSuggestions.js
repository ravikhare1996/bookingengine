/* Presentation ranking only; API values remain unchanged. */
window.FlightAirportSuggestions = {
 rank: function(cities, term) {
  var query=term.trim().toLowerCase();
  function score(city) {
   var label=String(city.flightFrom || city.flightTo || '').toLowerCase();
   var code=String(city.airportCode || city.cityCode || city.iataCode || '').toLowerCase();
   var tokens=label.split(/[^a-z0-9]+/).filter(Boolean);
   if(code===query || (query.length===3 && tokens.indexOf(query)!==-1)) return 0;
   if(label===query) return 1;
   if(tokens.some(function(word){return word.indexOf(query)===0;})) return 2;
   return label.indexOf(query)!==-1 ? 3 : 4;
  }
  return cities.map(function(city,index){return {city:city,index:index,score:score(city)};})
   .sort(function(a,b){return a.score-b.score || a.index-b.index;})
   .map(function(entry){return entry.city;});
 },
 escape: function(value) {
  return String(value == null ? '' : value).replace(/[&<>"']/g,function(c){
   return {'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c];
  });
 }
};
