<script lang="ts">
	export let size : string; 
    export let buttonText : string;
    export let color : string;
    export let borderSize : string;

</script>

<button class="btn-b w-{size} border-{borderSize} border-{color}">
	{buttonText}
</button>


<style>
    .btn-b{
    }
</style>

